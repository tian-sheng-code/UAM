<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="ServerBrowse.aspx.vb" Inherits="ServerBrowse" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

    <%-- select Server --%>
    <asp:ObjectDataSource ID="dtsServers" runat="server" TypeName="SystemAccessManager" DataObjectTypeName="SystemAccess" SelectMethod="GetServers" SortParameterName="rStrSort">
        <SelectParameters>
            <asp:ControlParameter ControlID="txtSearchSystemDesc" Name="rStrSystemDescription" Type="String" />
            <asp:ControlParameter ControlID="txtSearchDatabase" Name="rStrConnDatabaseName" Type="String" />
            <asp:ControlParameter ControlID="txtSearchServer" Name="rStrConnServerName" Type="String" />
            <asp:ControlParameter ControlID="lstSearchStatus" Name="rStrStatus" Type="String" PropertyName="SelectedValue" />
            <asp:Parameter Name="rObjMessage" Type="Object" Direction="ReturnValue" />
            <asp:Parameter DefaultValue="" Name="rStrApprover1_By" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsListStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSMASTERSTATUS" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsListUser" runat="server" SelectMethod="GetUserList" TypeName="ApprovalManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrUserGroupID" DefaultValue="APPROVER" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsListCondition" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSAPPROVALCONDITION" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsListUserIDFormat" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSUSERIDFORMAT" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsListPasswordType" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSPASSWORDTYPE" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- Module Title --%>
    <div class="col-12" style="margin-bottom: 25px;">
        <div class="title2">
            <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
        </div>
    </div>

    <%-- buttons --%>
    <div class="buttons" style="margin-bottom: 7px;">

        <div class="btn-group-customize btn-group">

            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>
                    <asp:Button ID="btnUpdateConnStatus" runat="server" Text="Update Conn Status" OnClick="btnUpdateConnStatus_Click" CssClass="cssButtonSemiLong" CausesValidation="false" />
                    <asp:Button ID="btnAddNewServer" runat="server" Text="Add New" OnClick="btnAddNewServer_Click" CssClass="cssButton" CausesValidation="false" />
                </ContentTemplate>
            </asp:UpdatePanel>
                     <asp:UpdateProgress ID="UpdateProgress1" DynamicLayout="true" runat="server" AssociatedUpdatePanelID="UpdatePanel1">
                        <ProgressTemplate>
                            <div class="progress">
                                    <div class="master-overlay" style="display:block;">
                                        <div class="overlay__inner">
                                            <div class="overlay__content"><span class="spinner"></span></div>
                                        </div>
                                    </div>
                            </div>
                        </ProgressTemplate>
                      </asp:UpdateProgress>
        </div>
    </div>


    <%-- search --%>

    <div class="accordion">
        <div class="card">
            <div class="card-header" id="headingOne">
                <h5 class="mb-0">
                    <button class="btn btn-card-header" type="button" data-toggle="collapse" data-target="#collapseOne" aria-expanded="true" aria-controls="collapseOne">
                        <asp:Label runat="server" ID="lblSearchPanel" Text="Search Panel" Font-Bold="true" />

                    </button>

                </h5>
                <div class="btn_search_panel_wrap">
                    <asp:Button ID="btnSearchServer" runat="server" Text="Search" OnClick="btnSearchServer_Click" Style="display: inline-block;" class="btn btn-accordion" />
                    <asp:Image ID="imgSpinner" CssClass="img_Spinner" runat="server" ImageUrl="~/Images/spinner.gif" Style="display: none" />
                </div>

            </div>

            <div id="collapseOne" class="collapse show" aria-labelledby="headingOne" data-parent="#accordionExample">
                <div class="card-body">

                    <div class="row">
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchSystemDesc" runat="server" Text="System Desc" />

                            <asp:TextBox ID="txtSearchSystemDesc" runat="server" CssClass="cssTextBox form-control input" MaxLength="80" />

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchDatabase" runat="server" Text="Database" />
                            <asp:TextBox ID="txtSearchDatabase" runat="server" CssClass="cssTextBox form-control input" MaxLength="80" />

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchServer" runat="server" Text="Server" />

                            <asp:TextBox ID="txtSearchServer" runat="server" CssClass="cssTextBox form-control input" MaxLength="80" />

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchStatus" runat="server" Text="Status" />

                            <asp:DropDownList ID="lstSearchStatus" runat="server" DataSourceID="dtsListStatus" DataTextField="Description" DataValueField="Code" CssClass="cssDropdown form-control input" />

                        </div>
                    </div>
                </div>
            </div>

        </div>
    </div>


    <asp:Panel ID="Panel1" runat="server" CssClass="cssSearchPanel" BorderWidth="1" Style="display: none;">
        <div class="cssSearchPanelDiv">
        </div>
    </asp:Panel>


    <asp:UpdatePanel ID="udpServerButton" runat="server">
        <ContentTemplate>


            <%-- buttons  
  <table cellpadding="0px" cellspacing="0px" style="margin-bottom:5px">
  <tr style="height:30px">
    <td style="width:100%; vertical-align:bottom"></td>
    <td style="text-align:right">
      <asp:Button ID="btnUpdateConnStatus" runat="server" Text="Update Conn Status" OnClick="btnUpdateConnStatus_Click" CssClass="cssButtonLong" CausesValidation="false" />        
    </td>
    <td style="width:10px; text-align:center">&nbsp;</td>
    <td style="text-align:right">
      <asp:Button ID="btnAddNewServer" runat="server" Text="Add New" OnClick="btnAddNewServer_Click" CssClass="cssButton" CausesValidation="false" />        
    </td>
    <td style="width:100px; text-align:center">      
    </td>
  </tr>
  </table>--%>
        </ContentTemplate>
    </asp:UpdatePanel>
    <%-- grid --%>
    <asp:UpdatePanel ID="udpServer" runat="server">
        <ContentTemplate>
            <div style="overflow: auto;">
                <UserDefined:CustomGridview ID="gvwServer" runat="server"
                    DataSourceID="dtsServers"
                    CellPadding="4"
                    PagerSettings-Position="Top"
                    AllowPaging="True"
                    DataKeyNames="System_Code"
                    AllowSorting="false"
                    EmptyDataText="There is no record found"
                    AutoGenerateColumns="False"
                    CssClass="table table-bordered table-condensed table-hover"
                    HeaderStyle-CssClass="cssGridViewHeader"
                    RowStyle-CssClass="cssGridViewRow"
                    AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                    PagerStyle-CssClass="cssGridPager"
                    EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow" ShowFooterWhenEmpty="False">
                    <AlternatingRowStyle CssClass="cssGridViewAlternatingRow" />
                    <Columns>
                       <%-- 0--%>
                        <asp:TemplateField HeaderText="" ItemStyle-Width="80px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" ItemStyle-CssClass="grid-Icon-col">
                            <HeaderTemplate>
                                <asp:ImageButton ID="btnMultiEdit" runat="server" ImageUrl="~/images/gridview/edit.png" CommandName="Edit" OnClick="btnMultiEdit_Click" Visible='<%# Not CBool(IsInEditMode) %>' />
                                <asp:ImageButton ID="btnMultiUpdate" runat="server" ImageUrl="~/images/gridview/ok.png" CommandName="Update" OnClick="btnMultiUpdate_Click" Visible='<%# CBool(IsInEditMode) %>' />
                                <asp:ImageButton ID="btnMultiCancel" runat="server" ImageUrl="~/images/gridview/cancel.png" CommandName="Cancel" OnClick="btnMultiCancel_Click" Visible='<%# CBool(IsInEditMode) %>' />

                            </HeaderTemplate>
                            <EditItemTemplate>
                                <asp:ImageButton ID="btnUpdate" runat="server" ImageUrl="~/images/gridview/ok.png" Style="height:18px;" CommandName="Update" OnClick="btnUpdate_Click" />
                                <asp:ImageButton ID="btnCancel" runat="server" ImageUrl="~/images/gridview/cancel.png" CommandName="Cancel" CausesValidation="false" />
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:ImageButton ID="btnEdit" runat="server" ImageUrl="~/images/gridview/edit.png" CommandName="Edit" Visible='<%# Not CBool(IsInEditMode) %>' CssClass="grid-Icon-col-centre" />
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" Width="80px" />
                        </asp:TemplateField>
                            <%-- 1--%>
                        <asp:TemplateField HeaderText="Conn Status" ItemStyle-Width="40px">
                            <EditItemTemplate>
                                <asp:Label ID="lblConnStatus" runat="server" Text='<%# Bind("Conn_Status") %>' ToolTip='<%# "Created By: " & Eval("Created_ByName") & vbCrLf & "Creation Date: " & Eval("Creation_Date") & vbCrLf & "Last Updated By: " & Eval("LastUpdated_ByName") & vbCrLf & "Last Updated Date: " & Eval("LastUpdated_Date") %>' />
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblConnStatus" runat="server" Text='<%# Bind("Conn_Status") %>' ToolTip='<%# "Created By: " & Eval("Created_ByName") & vbCrLf & "Creation Date: " & Eval("Creation_Date") & vbCrLf & "Last Updated By: " & Eval("LastUpdated_ByName") & vbCrLf & "Last Updated Date: " & Eval("LastUpdated_Date") %>' />
                            </ItemTemplate>
                            <ItemStyle Width="40px" />
                        </asp:TemplateField>    
                            <%-- 2--%>
                        <asp:TemplateField HeaderText="Sys Desc" SortExpression="System_Description" ItemStyle-Width="100px">
                            <EditItemTemplate>
                                <asp:TextBox ID="txtSystemDesc" runat="server" Text='<%# Bind("System_Description") %>' Width="100px" CssClass="cssTextBoxMandatory" MaxLength="80" />
                                <asp:HiddenField ID="txtSystemCode" runat="server" Value='<%# Bind("System_Code") %>' />
                                <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
                                <%-- System Description Validation --%>
                                <asp:RequiredFieldValidator ID="rfvSystemDesc" runat="server" ControlToValidate="txtSystemDesc" ErrorMessage="Please enter System Description" Display="None" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceSystemDesc" runat="Server" TargetControlID="rfvSystemDesc" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:HyperLink ID="hlSystemDesc" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/ServerEntry.aspx?id={0}", Eval("System_Code")) %>' Text='<%# Eval("System_Description")%>' Width="100px" Visible='<%# Not CBool(IsInEditMode) %>' ToolTip='<%# "Created By: " & Eval("Created_ByName") & vbCrLf & "Creation Date: " & Eval("Creation_Date") & vbCrLf & "Last Updated By: " & Eval("LastUpdated_ByName") & vbCrLf & "Last Updated Date: " & Eval("LastUpdated_Date") %>' Style="word-wrap: break-word" />
                                <asp:HiddenField ID="txtSystemCode" runat="server" Value='<%# Bind("System_Code") %>' />
                                <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
                                <asp:TextBox ID="txtSystemDesc" runat="server" Text='<%# Bind("System_Description") %>' Width="100px" CssClass="cssTextBoxMandatory" MaxLength="80" Visible='<%# IsInEditMode %>' />
                                <%-- System Description Validation --%>
                                <asp:RequiredFieldValidator ID="rfvSystemDesc" runat="server" ControlToValidate="txtSystemDesc" ErrorMessage="Please enter System Description" Display="None" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceSystemDesc" runat="Server" TargetControlID="rfvSystemDesc" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
                            </ItemTemplate>
                            <ItemStyle Width="100px" />
                        </asp:TemplateField>
                            <%-- 3--%>
                        <asp:TemplateField HeaderText="Company" SortExpression="System_CompanyName" ItemStyle-Width="70px">
                            <EditItemTemplate>
                                <asp:TextBox ID="txtSystemCompany" runat="server" Text='<%# Bind("System_CompanyName") %>' Width="70px" CssClass="cssTextBoxMandatory" MaxLength="80" />
                                <%-- System Company Validation --%>
                                <asp:RequiredFieldValidator ID="rfvSystemCompany" runat="server" ControlToValidate="txtSystemCompany" ErrorMessage="Please enter Company Name" Display="None" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceSystemCompany" runat="Server" TargetControlID="rfvSystemCompany" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:HyperLink ID="hlSystemCompany" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/ServerEntry.aspx?id={0}", Eval("System_Code")) %>' Text='<%# Eval("System_CompanyName")%>' Width="70px" Visible='<%# Not CBool(IsInEditMode) %>' ToolTip='<%# "Created By: " & Eval("Created_ByName") & vbCrLf & "Creation Date: " & Eval("Creation_Date") & vbCrLf & "Last Updated By: " & Eval("LastUpdated_ByName") & vbCrLf & "Last Updated Date: " & Eval("LastUpdated_Date") %>' Style="word-wrap: break-word" />
                                <asp:TextBox ID="txtSystemCompany" runat="server" Text='<%# Bind("System_CompanyName") %>' Width="70px" CssClass="cssTextBoxMandatory" MaxLength="80" Visible='<%# IsInEditMode %>' />
                                <%-- System Company Validation --%>
                                <asp:RequiredFieldValidator ID="rfvSystemCompany" runat="server" ControlToValidate="txtSystemCompany" ErrorMessage="Please enter Company Name" Display="None" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceSystemCompany" runat="Server" TargetControlID="rfvSystemCompany" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
                            </ItemTemplate>
                            <ItemStyle Width="70px" />
                        </asp:TemplateField>
                            <%-- 4--%>
                        <asp:TemplateField HeaderText="Server" SortExpression="Conn_ServerName" ItemStyle-Width="90px">
                            <EditItemTemplate>
                                <asp:TextBox ID="txtConnServer" runat="server" Text='<%# Bind("Conn_ServerName") %>' Width="90px" CssClass="cssTextBoxMandatory" MaxLength="80" />
                                <%-- Conn Server Validation --%>
                                <asp:RequiredFieldValidator ID="rfvConnServer" runat="server" ControlToValidate="txtConnServer" ErrorMessage="Please enter Server Name" Display="None" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceConnServer" runat="Server" TargetControlID="rfvConnServer" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:HyperLink ID="hlConnServer" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/ServerEntry.aspx?id={0}", Eval("System_Code")) %>' Text='<%# Eval("Conn_ServerName")%>' Width="90px" Visible='<%# Not CBool(IsInEditMode) %>' ToolTip='<%# "Created By: " & Eval("Created_ByName") & vbCrLf & "Creation Date: " & Eval("Creation_Date") & vbCrLf & "Last Updated By: " & Eval("LastUpdated_ByName") & vbCrLf & "Last Updated Date: " & Eval("LastUpdated_Date") %>' Style="word-wrap: break-word" />
                                <asp:TextBox ID="txtConnServer" runat="server" Text='<%# Bind("Conn_ServerName") %>' Width="90px" CssClass="cssTextBoxMandatory" MaxLength="80" Visible='<%# IsInEditMode %>' />
                                <%-- Conn Server Validation --%>
                                <asp:RequiredFieldValidator ID="rfvConnServer" runat="server" ControlToValidate="txtConnServer" ErrorMessage="Please enter Server Name" Display="None" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceConnServer" runat="Server" TargetControlID="rfvConnServer" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
                            </ItemTemplate>
                            <ItemStyle Width="90px" />
                        </asp:TemplateField>
                            <%-- 5--%>
                        <asp:TemplateField HeaderText="Database" SortExpression="Conn_DatabaseName" ItemStyle-Width="80px">
                            <EditItemTemplate>
                                <asp:TextBox ID="txtConnDatabase" runat="server" Text='<%# Bind("Conn_DatabaseName") %>' Width="80px" CssClass="cssTextBoxMandatory" MaxLength="80" />
                                <%-- Conn Database Validation --%>
                                <asp:RequiredFieldValidator ID="rfvConnDatabase" runat="server" ControlToValidate="txtConnDatabase" ErrorMessage="Please enter Database Name" Display="None" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceConnDatabase" runat="Server" TargetControlID="rfvConnDatabase" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:HyperLink ID="hlConnDatabase" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/ServerEntry.aspx?id={0}", Eval("System_Code")) %>' Text='<%# Eval("Conn_DatabaseName")%>' Width="80px" Visible='<%# Not CBool(IsInEditMode) %>' ToolTip='<%# "Created By: " & Eval("Created_ByName") & vbCrLf & "Creation Date: " & Eval("Creation_Date") & vbCrLf & "Last Updated By: " & Eval("LastUpdated_ByName") & vbCrLf & "Last Updated Date: " & Eval("LastUpdated_Date") %>' Style="word-wrap: break-word" />
                                <asp:TextBox ID="txtConnDatabase" runat="server" Text='<%# Bind("Conn_DatabaseName") %>' Width="80px" CssClass="cssTextBoxMandatory" MaxLength="80" Visible='<%# IsInEditMode %>' />
                                <%-- Conn Database Validation --%>
                                <asp:RequiredFieldValidator ID="rfvConnDatabase" runat="server" ControlToValidate="txtConnDatabase" ErrorMessage="Please enter Database Name" Display="None" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceConnDatabase" runat="Server" TargetControlID="rfvConnDatabase" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
                            </ItemTemplate>
                            <ItemStyle Width="80px" />
                        </asp:TemplateField>
                            <%-- 6--%>
                        <asp:TemplateField HeaderText="Conn User ID" SortExpression="Conn_UserID" ItemStyle-Width="80px">
                            <EditItemTemplate>
                                <asp:TextBox ID="txtConnUserID" runat="server" Text='<%# Bind("Conn_UserID") %>' Width="80px" CssClass="cssTextBoxMandatory" MaxLength="30" />
                                <%-- Conn User ID Validation --%>
                                <asp:RequiredFieldValidator ID="rfvConnUserID" runat="server" ControlToValidate="txtConnUserID" ErrorMessage="Please enter Connection user ID" Display="None" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceConnUserID" runat="Server" TargetControlID="rfvConnUserID" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:HyperLink ID="hlConnUserID" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/ServerEntry.aspx?id={0}", Eval("System_Code")) %>' Text='<%# Eval("Conn_UserID")%>' Width="80px" Visible='<%# Not CBool(IsInEditMode) %>' ToolTip='<%# "Created By: " & Eval("Created_ByName") & vbCrLf & "Creation Date: " & Eval("Creation_Date") & vbCrLf & "Last Updated By: " & Eval("LastUpdated_ByName") & vbCrLf & "Last Updated Date: " & Eval("LastUpdated_Date") %>' Style="word-wrap: break-word" />
                                <asp:TextBox ID="txtConnUserID" runat="server" Text='<%# Bind("Conn_UserID") %>' Width="80px" CssClass="cssTextBoxMandatory" MaxLength="30" Visible='<%# IsInEditMode %>' />
                                <%-- Conn User ID Validation --%>
                                <asp:RequiredFieldValidator ID="rfvConnUserID" runat="server" ControlToValidate="txtConnUserID" ErrorMessage="Please enter Connection user ID" Display="None" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceConnUserID" runat="Server" TargetControlID="rfvConnUserID" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
                            </ItemTemplate>
                            <ItemStyle Width="80px" />
                        </asp:TemplateField>
                            <%-- 7--%>
                        <asp:TemplateField HeaderText="Conn Password" ItemStyle-Width="70px">
                            <EditItemTemplate>
                                <asp:HiddenField ID="hidPassword" runat="server" Value='<%# Bind("Conn_Password") %>' />
                                <asp:TextBox ID="txtConnPassword" runat="server" Text='<%# Bind("Conn_Password") %>' Width="70px" CssClass="cssTextBoxMandatory" MaxLength="30" TextMode="Password" />
                                <%-- Conn Password Validation --%>
                                <%--<asp:RequiredFieldValidator ID="rfvConnPassword" runat="server" ControlToValidate="txtConnPassword" ErrorMessage="Please enter Connection Password" Display="None" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vceConnPassword" runat="Server" TargetControlID="rfvConnPassword"  CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> --%>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:HiddenField ID="hidPassword" runat="server" Value='<%# Bind("Conn_Password") %>' />
                                <asp:TextBox ID="txtConnPasswordReadOnly" runat="server" Text='<%# Bind("Conn_Password") %>' Width="70px" Enabled="false" CssClass="cssTextBoxReadOnly" Visible='<%# Not CBool(IsInEditMode) %>' TextMode="Password" ToolTip='<%# "Created By: " & Eval("Created_ByName") & vbCrLf & "Creation Date: " & Eval("Creation_Date") & vbCrLf & "Last Updated By: " & Eval("LastUpdated_ByName") & vbCrLf & "Last Updated Date: " & Eval("LastUpdated_Date") %>' />
                                <asp:TextBox ID="txtConnPassword" runat="server" Text='<%# Bind("Conn_Password") %>' Width="70px" CssClass="cssTextBoxMandatory" MaxLength="30" Visible='<%# IsInEditMode %>' TextMode="Password" />
                                <%-- Conn Password Validation --%>
                                <%--<asp:RequiredFieldValidator ID="rfvConnPassword" runat="server" ControlToValidate="txtConnPassword" ErrorMessage="Please enter Connection Password" Display="None" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vceConnPassword" runat="Server" TargetControlID="rfvConnPassword"  CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> --%>
                            </ItemTemplate>
                            <ItemStyle Width="70px" />
                        </asp:TemplateField>
                            <%-- 8--%>
                        <asp:TemplateField HeaderText="Table Name" SortExpression="Access_TableName" ItemStyle-Width="70px">
                            <EditItemTemplate>
                                <asp:TextBox ID="txtAccessTableName" runat="server" Text='<%# Bind("Access_TableName") %>' Width="70px" CssClass="cssTextBoxMandatory" MaxLength="60" />
                                <%-- Access Table Name Validation --%>
                                <asp:RequiredFieldValidator ID="rfvAccessTableName" runat="server" ControlToValidate="txtAccessTableName" ErrorMessage="Please enter Table Name" Display="None" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceAccessTableName" runat="Server" TargetControlID="rfvAccessTableName" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:HyperLink ID="hlAccessTableName" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/ServerEntry.aspx?id={0}", Eval("System_Code")) %>' Text='<%# Eval("Access_TableName")%>' Width="70px" Visible='<%# Not CBool(IsInEditMode) %>' ToolTip='<%# "Created By: " & Eval("Created_ByName") & vbCrLf & "Creation Date: " & Eval("Creation_Date") & vbCrLf & "Last Updated By: " & Eval("LastUpdated_ByName") & vbCrLf & "Last Updated Date: " & Eval("LastUpdated_Date") %>' Style="word-wrap: break-word" />
                                <asp:TextBox ID="txtAccessTableName" runat="server" Text='<%# Bind("Access_TableName") %>' Width="70px" CssClass="cssTextBoxMandatory" MaxLength="60" Visible='<%# IsInEditMode %>' />
                                <%-- Access Table Name Validation --%>
                                <asp:RequiredFieldValidator ID="rfvAccessTableName" runat="server" ControlToValidate="txtAccessTableName" ErrorMessage="Please enter Table Name" Display="None" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceAccessTableName" runat="Server" TargetControlID="rfvAccessTableName" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
                            </ItemTemplate>
                            <ItemStyle Width="70px" />
                        </asp:TemplateField>
                            <%-- 9--%>
                        <asp:TemplateField HeaderText="User ID Field" SortExpression="Access_UserIDField" ItemStyle-Width="70px">
                            <EditItemTemplate>
                                <asp:TextBox ID="txtAccessUserIDField" runat="server" Text='<%# Bind("Access_UserIDField") %>' Width="70px" CssClass="cssTextBoxMandatory" MaxLength="60" />
                                <%-- Access User ID Validation --%>
                                <asp:RequiredFieldValidator ID="rfvAccessUserIDField" runat="server" ControlToValidate="txtAccessUserIDField" ErrorMessage="Please enter User ID Field" Display="None" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceAccessUserIDField" runat="Server" TargetControlID="rfvAccessUserIDField" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:HyperLink ID="hlAccessUserIDField" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/ServerEntry.aspx?id={0}", Eval("System_Code")) %>' Text='<%# Eval("Access_UserIDField")%>' Width="70px" Visible='<%# Not CBool(IsInEditMode) %>' ToolTip='<%# "Created By: " & Eval("Created_ByName") & vbCrLf & "Creation Date: " & Eval("Creation_Date") & vbCrLf & "Last Updated By: " & Eval("LastUpdated_ByName") & vbCrLf & "Last Updated Date: " & Eval("LastUpdated_Date") %>' />
                                <asp:TextBox ID="txtAccessUserIDField" runat="server" Text='<%# Bind("Access_UserIDField") %>' Width="70px" CssClass="cssTextBoxMandatory" MaxLength="60" Visible='<%# IsInEditMode %>' />
                                <%-- Access User ID Validation --%>
                                <asp:RequiredFieldValidator ID="rfvAccessUserIDField" runat="server" ControlToValidate="txtAccessUserIDField" ErrorMessage="Please enter User ID Field" Display="None" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceAccessUserIDField" runat="Server" TargetControlID="rfvAccessUserIDField" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
                            </ItemTemplate>
                            <ItemStyle Width="70px" />
                        </asp:TemplateField>
                            <%-- 10--%>
                        <asp:TemplateField HeaderText="Status Field" SortExpression="Access_StatusField" ItemStyle-Width="70px">
                            <EditItemTemplate>
                                <asp:TextBox ID="txtAccessStatusField" runat="server" Text='<%# Bind("Access_StatusField") %>' Width="70px" CssClass="cssTextBoxMandatory" MaxLength="60" />
                                <%-- Access Status Validation --%>
                                <asp:RequiredFieldValidator ID="rfvAccessStatusField" runat="server" ControlToValidate="txtAccessStatusField" ErrorMessage="Please enter Status Field" Display="None" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceAccessStatusField" runat="Server" TargetControlID="rfvAccessStatusField" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:HyperLink ID="hlAccessUserStatusField" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/ServerEntry.aspx?id={0}", Eval("System_Code")) %>' Text='<%# Eval("Access_StatusField")%>' Width="70px" Visible='<%# Not CBool(IsInEditMode) %>' ToolTip='<%# "Created By: " & Eval("Created_ByName") & vbCrLf & "Creation Date: " & Eval("Creation_Date") & vbCrLf & "Last Updated By: " & Eval("LastUpdated_ByName") & vbCrLf & "Last Updated Date: " & Eval("LastUpdated_Date") %>' />
                                <asp:TextBox ID="txtAccessStatusField" runat="server" Text='<%# Bind("Access_StatusField") %>' Width="70px" CssClass="cssTextBoxMandatory" MaxLength="60" Visible='<%# IsInEditMode %>' />
                                <%-- Access Status Validation --%>
                                <asp:RequiredFieldValidator ID="rfvAccessStatusField" runat="server" ControlToValidate="txtAccessStatusField" ErrorMessage="Please enter Status Field" Display="None" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceAccessStatusField" runat="Server" TargetControlID="rfvAccessStatusField" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
                            </ItemTemplate>
                            <ItemStyle Width="70px" />
                        </asp:TemplateField>
                            <%-- 11--%>
                        <asp:TemplateField HeaderText="Status Inactive Value" SortExpression="Access_StatusInactiveValue" ItemStyle-Width="60px">
                            <EditItemTemplate>
                                <asp:TextBox ID="txtAccessStatusInactiveValue" runat="server" Text='<%# Bind("Access_StatusInactiveValue") %>' Width="60px" CssClass="cssTextBoxMandatory" MaxLength="30" />
                                <%-- Access Status Inactive Value Validation --%>
                                <asp:RequiredFieldValidator ID="rfvAccessStatusInactiveValue" runat="server" ControlToValidate="txtAccessStatusInactiveValue" ErrorMessage="Please enter Status Inactive Value" Display="None" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceAccessStatusInactiveValue" runat="Server" TargetControlID="rfvAccessStatusInactiveValue" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:HyperLink ID="hlAccessStatusInactiveValue" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/ServerEntry.aspx?id={0}", Eval("System_Code")) %>' Text='<%# Eval("Access_StatusInactiveValue")%>' Width="60px" Visible='<%# Not CBool(IsInEditMode) %>' ToolTip='<%# "Created By: " & Eval("Created_ByName") & vbCrLf & "Creation Date: " & Eval("Creation_Date") & vbCrLf & "Last Updated By: " & Eval("LastUpdated_ByName") & vbCrLf & "Last Updated Date: " & Eval("LastUpdated_Date") %>' />
                                <asp:TextBox ID="txtAccessStatusInactiveValue" runat="server" Text='<%# Bind("Access_StatusInactiveValue") %>' Width="60px" CssClass="cssTextBoxMandatory" MaxLength="30" Visible='<%# IsInEditMode %>' />
                                <%-- Access Status Inactive Value Validation --%>
                                <asp:RequiredFieldValidator ID="rfvAccessStatusInactiveValue" runat="server" ControlToValidate="txtAccessStatusInactiveValue" ErrorMessage="Please enter Status Inactive Value" Display="None" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceAccessStatusInactiveValue" runat="Server" TargetControlID="rfvAccessStatusInactiveValue" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
                            </ItemTemplate>
                            <ItemStyle Width="60px" />
                        </asp:TemplateField>
                            <%-- 12--%>
                        <asp:TemplateField HeaderText="Remark" ItemStyle-Width="100px">
                            <EditItemTemplate>
                                <asp:TextBox ID="txtRemark" runat="server" Text='<%# Bind("Remark") %>' CssClass="cssTextBox" Width="100px" />
                                <%-- RemarkValidation --%>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:HyperLink ID="hlRemark" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/ServerEntry.aspx?id={0}", Eval("System_Code")) %>' Text='<%# Eval("Remark")%>' Width="100px" Visible='<%# Not CBool(IsInEditMode) %>' ToolTip='<%# "Created By: " & Eval("Created_ByName") & vbCrLf & "Creation Date: " & Eval("Creation_Date") & vbCrLf & "Last Updated By: " & Eval("LastUpdated_ByName") & vbCrLf & "Last Updated Date: " & Eval("LastUpdated_Date") %>' Style="word-wrap: break-word" />
                                <asp:TextBox ID="txtRemark" runat="server" Text='<%# Bind("Remark") %>' CssClass="cssTextBox" Width="100px" Visible='<%# IsInEditMode %>' />
                                <%-- Remark Validation --%>
                            </ItemTemplate>
                            <ItemStyle Width="100px" />
                        </asp:TemplateField>
                            <%-- 13--%>
                        <asp:TemplateField HeaderText="Navigate Url" ItemStyle-Width="120px" SortExpression="Navigate_Url">
                            <EditItemTemplate>
                                <asp:TextBox ID="txtNavigateUrl" runat="server" Text='<%# Bind("Navigate_Url") %>' CssClass="cssTextBox" Width="120px" />
                                <%-- RemarkValidation --%>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:HyperLink ID="hlNavigateUrl" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/ServerEntry.aspx?id={0}", Eval("System_Code")) %>' Text='<%# Eval("Navigate_Url")%>' Width="120px" Visible='<%# Not CBool(IsInEditMode) %>' ToolTip='<%# "Created By: " & Eval("Created_ByName") & vbCrLf & "Creation Date: " & Eval("Creation_Date") & vbCrLf & "Last Updated By: " & Eval("LastUpdated_ByName") & vbCrLf & "Last Updated Date: " & Eval("LastUpdated_Date") %>' Style="word-wrap: break-word" />
                                <asp:TextBox ID="txtNavigateUrl" runat="server" Text='<%# Bind("Navigate_Url") %>' CssClass="cssTextBox" Width="120px" Visible='<%# IsInEditMode %>' />
                                <%-- Remark Validation --%>
                            </ItemTemplate>
                            <ItemStyle Width="120px" />
                        </asp:TemplateField>
                            <%-- 14--%>
                        <asp:TemplateField HeaderText="User ID Format" SortExpression="UserID_Format" ItemStyle-Width="70px">
                            <EditItemTemplate>
                                <asp:DropDownList ID="lstUserIDFormat" runat="server" DataSourceID="dtsListUserIDFormat" DataTextField="Description" DataValueField="Code" Width="65px" CssClass="cssDropdownMandatory" SelectedValue='<%# Bind("UserID_Format") %>' />
                                <%-- Status Validation --%>
                                <asp:RequiredFieldValidator ID="rfvUserIDFormat" runat="server" ControlToValidate="lstUserIDFormat" ErrorMessage="Please Select Format" Display="None" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceUserIDFormat" runat="Server" TargetControlID="rfvUserIDFormat" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:HyperLink ID="hlUserIDFormat" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/ServerEntry.aspx?id={0}", Eval("System_Code")) %>' Text='<%# Eval("UserID_Format_Desc")%>' Width="65px" Visible='<%# Not CBool(IsInEditMode) %>' ToolTip='<%# "Created By: " & Eval("Created_ByName") & vbCrLf & "Creation Date: " & Eval("Creation_Date") & vbCrLf & "Last Updated By: " & Eval("LastUpdated_ByName") & vbCrLf & "Last Updated Date: " & Eval("LastUpdated_Date") %>' />
                                <asp:DropDownList ID="lstUserIDFormat" runat="server" DataSourceID="dtsListUserIDFormat" DataTextField="Description" Width="65px" DataValueField="Code" CssClass="cssDropdownMandatory" SelectedValue='<%# Bind("UserID_Format") %>' Visible='<%# IsInEditMode %>' />
                                <%-- Status Validation --%>
                                <asp:RequiredFieldValidator ID="rfvUserIDFormat" runat="server" ControlToValidate="lstUserIDFormat" ErrorMessage="Please Select Format" Display="None" Enabled='<%# IsInEditMode %>' />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceUserIDFormat" runat="Server" TargetControlID="rfvUserIDFormat" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
                            </ItemTemplate>
                            <ItemStyle Width="70px" />
                        </asp:TemplateField>
                            <%-- 15--%>
                        <asp:TemplateField HeaderText="Password Type" SortExpression="Password_Type" ItemStyle-Width="70px">
                            <EditItemTemplate>
                                <asp:DropDownList ID="lstPasswordType" runat="server" DataSourceID="dtsListPasswordType" DataTextField="Description" DataValueField="Code" Width="65px" CssClass="cssDropdownMandatory" SelectedValue='<%# Bind("Password_Type") %>' />
                                <%-- Status Validation --%>
                                <asp:RequiredFieldValidator ID="rfvPasswordType" runat="server" ControlToValidate="lstPasswordType" ErrorMessage="Please Select Type" Display="None" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vcePasswordType" runat="Server" TargetControlID="rfvPasswordType" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:HyperLink ID="hlPasswordType" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/ServerEntry.aspx?id={0}", Eval("System_Code")) %>' Text='<%# Eval("Password_Type_Desc")%>' Width="65px" Visible='<%# Not CBool(IsInEditMode) %>' ToolTip='<%# "Created By: " & Eval("Created_ByName") & vbCrLf & "Creation Date: " & Eval("Creation_Date") & vbCrLf & "Last Updated By: " & Eval("LastUpdated_ByName") & vbCrLf & "Last Updated Date: " & Eval("LastUpdated_Date") %>' />
                                <asp:DropDownList ID="lstPasswordType" runat="server" DataSourceID="dtsListPasswordType" DataTextField="Description" Width="65px" DataValueField="Code" CssClass="cssDropdownMandatory" SelectedValue='<%# Bind("Password_Type") %>' Visible='<%# IsInEditMode %>' />
                                <%-- Status Validation --%>
                                <asp:RequiredFieldValidator ID="rfvPasswordType" runat="server" ControlToValidate="lstPasswordType" ErrorMessage="Please Select Type" Display="None" Enabled='<%# IsInEditMode %>' />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vcePasswordType" runat="Server" TargetControlID="rfvPasswordType" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
                            </ItemTemplate>
                            <ItemStyle Width="70px" />
                        </asp:TemplateField>
                            <%-- 16--%>
                        <asp:TemplateField HeaderText="Status" SortExpression="Status" ItemStyle-Width="70px">
                            <EditItemTemplate>
                                <asp:DropDownList ID="lstStatus" runat="server" DataSourceID="dtsListStatus" DataTextField="Description" DataValueField="Code" Width="65px" CssClass="cssDropdownMandatory" SelectedValue='<%# Bind("Status") %>' />
                                <%-- Status Validation --%>
                                <asp:RequiredFieldValidator ID="rfvStatus" runat="server" ControlToValidate="lstStatus" ErrorMessage="Please Select Status" Display="None" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceStatus" runat="Server" TargetControlID="rfvStatus" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:HyperLink ID="hlStatus" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/ServerEntry.aspx?id={0}", Eval("System_Code")) %>' Text='<%# Eval("Status_Description")%>' Width="65px" Visible='<%# Not CBool(IsInEditMode) %>' ToolTip='<%# "Created By: " & Eval("Created_ByName") & vbCrLf & "Creation Date: " & Eval("Creation_Date") & vbCrLf & "Last Updated By: " & Eval("LastUpdated_ByName") & vbCrLf & "Last Updated Date: " & Eval("LastUpdated_Date") %>' />
                                <asp:DropDownList ID="lstStatus" runat="server" DataSourceID="dtsListStatus" DataTextField="Description" Width="65px" DataValueField="Code" CssClass="cssDropdownMandatory" SelectedValue='<%# Bind("Status") %>' Visible='<%# IsInEditMode %>' />
                                <%-- Status Validation --%>
                                <asp:RequiredFieldValidator ID="rfvStatus" runat="server" ControlToValidate="lstStatus" ErrorMessage="Please Select Status" Display="None" Enabled='<%# IsInEditMode %>' />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceStatus" runat="Server" TargetControlID="rfvStatus" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
                            </ItemTemplate>
                            <ItemStyle Width="70px" />
                        </asp:TemplateField>
                            <%-- 17--%>
                        <asp:TemplateField HeaderText="Approval Condition" SortExpression="Approval_Condition" ItemStyle-Width="90px">
                            <EditItemTemplate>
                                <asp:DropDownList ID="lstCondition" runat="server" DataSourceID="dtsListCondition" DataTextField="Description" DataValueField="Code" Width="90px" CssClass="cssDropdownMandatory" SelectedValue='<%# Bind("ApprovalCondition_Code") %>' />
                                <%-- condition Validation --%>
                                <asp:RequiredFieldValidator ID="rfvCondition" runat="server" ControlToValidate="lstCondition" ErrorMessage="Please Select Condition" Display="None" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceCondition" runat="Server" TargetControlID="rfvCondition" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
                                <asp:CustomValidator ID="cvConditionApprover" runat="server" ErrorMessage="Please select approver" OnServerValidate="cvApproverCondition_OnServerValidate" Display="None" ControlToValidate="lstCondition" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceConditionApprover2" runat="Server" TargetControlID="cvConditionApprover" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                <asp:CustomValidator ID="cvApprover" runat="server" ErrorMessage="Approver 1 and 2 cannot be assigned to the same user" OnServerValidate="cvApprover_OnServerValidate" Display="None" ControlToValidate="lstCondition" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceApprover2" runat="Server" TargetControlID="cvApprover" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />

                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:HyperLink ID="hlCondition" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/ServerEntry.aspx?id={0}", Eval("System_Code")) %>' Text='<%# Eval("ApprovalCondition_Description")%>' Width="90px" Visible='<%# Not CBool(IsInEditMode) %>' ToolTip='<%# "Created By: " & Eval("Created_ByName") & vbCrLf & "Creation Date: " & Eval("Creation_Date") & vbCrLf & "Last Updated By: " & Eval("LastUpdated_ByName") & vbCrLf & "Last Updated Date: " & Eval("LastUpdated_Date") %>' />
                                <asp:DropDownList ID="lstCondition" runat="server" DataSourceID="dtsListCondition" DataTextField="Description" DataValueField="Code" Width="90px" CssClass="cssDropdownMandatory" SelectedValue='<%# Bind("ApprovalCondition_Code") %>' Visible='<%# IsInEditMode %>' />
                                <%-- condition Validation --%>
                                <asp:RequiredFieldValidator ID="rfvCondition" runat="server" ControlToValidate="lstCondition" ErrorMessage="Please Select Condition" Display="None" Enabled='<%# IsInEditMode %>' />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceCondition" runat="Server" TargetControlID="rfvCondition" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
                                <asp:CustomValidator ID="cvConditionApproverMulti" runat="server" ErrorMessage="Please select approver" OnServerValidate="cvApproverConditionMulti_OnServerValidate" Display="None" ControlToValidate="lstCondition" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceConditionApproverMulti2" runat="Server" TargetControlID="cvConditionApproverMulti" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                <asp:CustomValidator ID="cvApproverMulti" runat="server" ErrorMessage="Approver 1 and 2 cannot be assigned to the same user" OnServerValidate="cvApproverMulti_OnServerValidate" Display="None" ControlToValidate="lstCondition" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceApproverMulti2" runat="Server" TargetControlID="cvApproverMulti" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />

                            </ItemTemplate>
                            <ItemStyle Width="90px" />
                        </asp:TemplateField>
                            <%-- 18--%>
                        <asp:TemplateField HeaderText="Approver 1" SortExpression="Approver1" ItemStyle-Width="100px">
                            <EditItemTemplate>
                                <asp:DropDownList ID="lstApprover1" runat="server" DataSourceID="dtsListUser" OnDataBound="lstApprover_DataBound" DataTextField="User_Name" DataValueField="User_ID" Width="100px" CssClass="cssDropdownMandatory"  />
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:HyperLink ID="hlApproverName1" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/ServerEntry.aspx?id={0}", Eval("System_Code")) %>' Text='<%# Eval("Approver1_ByName")%>' Width="100px" Visible='<%# Not CBool(IsInEditMode) %>' ToolTip='<%# "Created By: " & Eval("Created_ByName") & vbCrLf & "Creation Date: " & Eval("Creation_Date") & vbCrLf & "Last Updated By: " & Eval("LastUpdated_ByName") & vbCrLf & "Last Updated Date: " & Eval("LastUpdated_Date") %>' />
                                <asp:HiddenField ID="txtApproverID1" runat="server" Value='<%# Bind("Approver1_By") %>' />
                                <asp:DropDownList ID="lstApprover1" runat="server" DataSourceID="dtsListUser" OnDataBound="lstApprover_DataBound" DataTextField="User_Name" DataValueField="User_ID" Width="100px" CssClass="cssDropdownMandatory"  Visible='<%# IsInEditMode %>' />
                            </ItemTemplate>
                            <ItemStyle Width="100px" />
                        </asp:TemplateField>
                            <%-- 19--%>
                        <asp:TemplateField HeaderText="Approver 2" SortExpression="Approver2" ItemStyle-Width="100px">
                            <EditItemTemplate>
                                <asp:DropDownList ID="lstApprover2" runat="server" DataSourceID="dtsListUser" OnDataBound="lstApprover_DataBound" DataTextField="User_Name" DataValueField="User_ID" Width="100px" CssClass="cssDropdownMandatory" />
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:HyperLink ID="hlApproverName2" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/ServerEntry.aspx?id={0}", Eval("System_Code")) %>' Text='<%# Eval("Approver2_ByName")%>' Width="100px" Visible='<%# Not CBool(IsInEditMode) %>' ToolTip='<%# "Created By: " & Eval("Created_ByName") & vbCrLf & "Creation Date: " & Eval("Creation_Date") & vbCrLf & "Last Updated By: " & Eval("LastUpdated_ByName") & vbCrLf & "Last Updated Date: " & Eval("LastUpdated_Date") %>' />
                                <asp:HiddenField ID="txtApproverID2" runat="server" Value='<%# Bind("Approver2_By") %>' />
                                <asp:DropDownList ID="lstApprover2" runat="server" DataSourceID="dtsListUser" OnDataBound="lstApprover_DataBound" DataTextField="User_Name" DataValueField="User_ID" Width="100px" CssClass="cssDropdownMandatory"  Visible='<%# IsInEditMode %>' />
                            </ItemTemplate>
                            <ItemStyle Width="100px" />
                        </asp:TemplateField>
                            <%--20--%>
                        <asp:TemplateField HeaderText="EMS_Api_Token_URL" SortExpression="EMS_Api_Token_URL">
                            <EditItemTemplate>
                                <asp:TextBox ID="txtEMSApiTokenURL" runat="server" Text='<%# Bind("EMS_Api_Token_URL") %>'></asp:TextBox>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblEMSApiTokenURL" runat="server" Text='<%# Bind("EMS_Api_Token_URL") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                            <%-- 21--%>
                        <asp:TemplateField HeaderText="EMS_Api_URL" SortExpression="EMS_Api_URL">
                            <EditItemTemplate>
                                <asp:TextBox ID="txtEMSApiURL" runat="server" Text='<%# Bind("EMS_Api_URL") %>'></asp:TextBox>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblEMSApiURL" runat="server" Text='<%# Bind("EMS_Api_URL") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                            <%-- 22--%>
                        <asp:TemplateField HeaderText="EMS_Api_Client_Id" SortExpression="EMS_Api_Client_Id">
                            <EditItemTemplate>
                                <asp:TextBox ID="txtEMSApiClientId" runat="server" Text='<%# Bind("EMS_Api_Client_Id") %>'></asp:TextBox>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblEMSApiClientId" runat="server" Text='<%# Bind("EMS_Api_Client_Id") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                            <%-- 23--%>
                        <asp:TemplateField HeaderText="EMS_Api_Client_Secret" SortExpression="EMS_Api_Client_Secret">
                            <EditItemTemplate>
                                <asp:TextBox ID="txtEMSApiClientSecret" runat="server" Text='<%# Bind("EMS_Api_Client_Secret") %>'></asp:TextBox>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblEMSApiClientSecret" runat="server" Text='<%# Bind("EMS_Api_Client_Secret") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                            <%-- 24--%>
                        <asp:TemplateField HeaderText="EMS_Project_Id" SortExpression="EMS_Project_Id">
                            <EditItemTemplate>
                                <asp:TextBox ID="txtEMSProjectId" runat="server" Text='<%# Bind("EMS_Project_Id") %>'></asp:TextBox>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblEMSProjectId" runat="server" Text='<%# Bind("EMS_Project_Id") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                            <%-- 25--%>
                        <asp:TemplateField HeaderText="EMS_Project_Code" SortExpression="EMS_Project_Code">
                            <EditItemTemplate>
                                <asp:TextBox ID="txtEMSProjectCode" runat="server" Text='<%# Bind("EMS_Project_Code") %>'></asp:TextBox>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblEMSProjectCode" runat="server" Text='<%# Bind("EMS_Project_Code") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <EmptyDataRowStyle CssClass="cssGridViewEmptyDataRow" />
                    <HeaderStyle CssClass="cssGridViewHeader" />
                    <PagerSettings Position="Top" />
                    <PagerStyle CssClass="cssGridPager" />
                    <RowStyle CssClass="cssGridViewRow" />
                </UserDefined:CustomGridview>
                <asp:Panel ID="pnlAddNewServerTitle" runat="server" Visible="false">
                  <%--  <table>
                        <tr>
                            <td></td>
                            <td class="cssLabel" style="width: 105px">
                                <asp:Label ID="lblSystemDescTitle" runat="server" Text="Sys Desc" /></td>
                            <td class="cssLabel" style="width: 75px">
                                <asp:Label ID="lblSystemCompanyTitle" runat="server" Text="Company" /></td>
                            <td class="cssLabel" style="width: 95px">
                                <asp:Label ID="lblConnServerTitle" runat="server" Text="Server" /></td>
                            <td class="cssLabel" style="width: 85px">
                                <asp:Label ID="lblConnDatabaseTitle" runat="server" Text="Database" /></td>
                            <td class="cssLabel" style="width: 75px">
                                <asp:Label ID="lblConnUserIDTitle" runat="server" Text="Conn User ID" /></td>
                            <td class="cssLabel" style="width: 73px">
                                <asp:Label ID="lblConnPasswordTitle" runat="server" Text="Conn Password" /></td>
                            <td class="cssLabel" style="width: 75px">
                                <asp:Label ID="lblAccessTableNameTitle" runat="server" Text="Table Name" /></td>
                            <td class="cssLabel" style="width: 70px">
                                <asp:Label ID="lblAccessUserIDFieldTitle" runat="server" Text="User ID Field" /></td>
                            <td class="cssLabel" style="width: 70px">
                                <asp:Label ID="lblAccessStatusFieldTitle" runat="server" Text="Status Field" /></td>
                            <td class="cssLabel" style="width: 65px">
                                <asp:Label ID="lblAccessStatusInactiveValueTitle" runat="server" Text="Status Inactive Value" /></td>
                            <td class="cssLabel" style="width: 103px">
                                <asp:Label ID="lblRemarkTitle" runat="server" Text="Remark" /></td>
                            <td class="cssLabel" style="width: 123px">
                                <asp:Label ID="lblNavigateUrlTitle" runat="server" Text="Navigate Url" /></td>
                            <td class="cssLabel" style="width: 74px">
                                <asp:Label ID="lblUserIDFormatTitle" runat="server" Text="User ID Format" /></td>
                            <td class="cssLabel" style="width: 74px">
                                <asp:Label ID="lblPasswordTypeTitle" runat="server" Text="password" /></td>
                            <td class="cssLabel" style="width: 74px">
                                <asp:Label ID="lblStatusTitle" runat="server" Text="Status" /></td>
                            <td class="cssLabel" style="width: 94px">
                                <asp:Label ID="lblConditionTitle" runat="server" Text="Approval Condition" /></td>
                            <td class="cssLabel" style="width: 104px">
                                <asp:Label ID="lblApprover1Title" runat="server" Text="Approver 1" /></td>
                            <td class="cssLabel" style="width: 104px">
                                <asp:Label ID="lblApprover2Title" runat="server" Text="Approver 2" /></td>
                        </tr>
                    </table>--%>
                </asp:Panel>
                <asp:Panel ID="pnlAddNewServer" runat="server" Visible="false">
                    <%-- <table style="padding-top:2px;padding-bottom: 2px;padding-left: 4px;padding-right: 4px;" >--%>
                    <table>
                        <tr>
                            <td>
                                <div style="width:40px;padding:5px;">

                                
                                <asp:ImageButton ID="btnAddNew" runat="server" ImageUrl="~/images/gridview/add.png" OnClick="btnAddServer_Click" />
                                <asp:ImageButton ID="btnCancel" runat="server" ImageUrl="~/images/gridview/cancel.png" OnClick="btnCancelServer_Click" CausesValidation="false" />
                            </div>
                                    </td>
                       
                            <td>
                                <asp:Label ID="lblSystemDescTitle" runat="server" Text="Sys Desc" />
                                <asp:TextBox ID="txtSystemDescNew" runat="server" Text='<%# Bind("System_Description") %>' Width="100px" CssClass="cssTextBoxMandatory" MaxLength="80" />
                                <%-- System Description Validation --%>

                                <asp:RequiredFieldValidator ID="rfvSystemDescNew" runat="server" ControlToValidate="txtSystemDescNew" ErrorMessage="Please enter System Description" Display="None" Enabled="false" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceSystemDescNew" runat="Server" TargetControlID="rfvSystemDescNew" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
                            </td>
                            <td>
                                <asp:Label ID="lblSystemCompanyTitle" runat="server" Text="Company" Width="100px" />
                                <asp:TextBox ID="txtSystemCompanyNew" runat="server" Text='<%# Bind("System_CompanyName") %>' Width="100px" CssClass="cssTextBoxMandatory" MaxLength="80" />
                                <%-- System Company Validation --%>
                                <asp:RequiredFieldValidator ID="rfvSystemCompanyNew" runat="server" ControlToValidate="txtSystemCompanyNew" ErrorMessage="Please enter Company" Display="None" Enabled="false" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceSystemCompanyNew" runat="Server" TargetControlID="rfvSystemCompanyNew" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
                            </td>
                            <td>
                                <asp:Label ID="lblConnServerTitle" runat="server" Text="Server" Width="150px" />
                                <asp:TextBox ID="txtConnServerNew" runat="server" Text='<%# Bind("Conn_ServerName") %>' Width="150px" CssClass="cssTextBoxMandatory" MaxLength="80" />
                                <%-- Conn Server Validation --%>
                                <asp:RequiredFieldValidator ID="rfvConnServerNew" runat="server" ControlToValidate="txtConnServerNew" ErrorMessage="Please enter Server Name" Display="None" Enabled="false" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceConnServerNew" runat="Server" TargetControlID="rfvConnServerNew" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
                            </td>
                            <td>
                                <asp:Label ID="lblConnDatabaseTitle" runat="server" Text="Database" />
                                <asp:TextBox ID="txtConnDatabaseNew" runat="server" Text='<%# Bind("Conn_DatabaseName") %>' Width="83px" CssClass="cssTextBoxMandatory" MaxLength="80" />
                                <%-- Conn Database Validation --%>
                                <asp:RequiredFieldValidator ID="rfvConnDatabaseNew" runat="server" ControlToValidate="txtConnDatabaseNew" ErrorMessage="Please enter Database Name" Display="None" Enabled="false" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceConnDatabaseNew" runat="Server" TargetControlID="rfvConnDatabaseNew" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
                            </td>
                            <td>
                                  <asp:Label ID="lblConnUserIDTitle" runat="server" Text="Conn User ID" />
                                <asp:TextBox ID="txtConnUserIDNew" runat="server" Text='<%# Bind("Conn_UserID") %>' Width="83px" CssClass="cssTextBoxMandatory" MaxLength="30" />
                                <%-- Conn User ID Validation --%>
                                <asp:RequiredFieldValidator ID="rfvConnUserIDNew" runat="server" ControlToValidate="txtConnUserIDNew" ErrorMessage="Please enter Connection User ID" Display="None" Enabled="false" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceConnUserIDNew" runat="Server" TargetControlID="rfvConnUserIDNew" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
                            </td>
                            <td>
                                  <asp:Label ID="lblConnPasswordTitle" runat="server" Text="Conn Password" />
                                <asp:TextBox ID="txtConnPasswordNew" runat="server" Text='<%# Bind("Conn_Password") %>' Width="78px" CssClass="cssTextBoxMandatory" MaxLength="30" TextMode="Password" />
                                <%-- Conn Password Validation --%>
                                <asp:RequiredFieldValidator ID="rfvConnPasswordNew" runat="server" ControlToValidate="txtConnPasswordNew" ErrorMessage="Please enter Connection Password" Display="None" Enabled="false" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceConnPasswordNew" runat="Server" TargetControlID="rfvConnPasswordNew" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
                            </td>
                            <td>
                                   <asp:Label ID="lblAccessTableNameTitle" runat="server" Text="Table Name" />
                                <asp:TextBox ID="txtAccessTableNameNew" runat="server" Text='<%# Bind("Access_TableName") %>' Width="73px" CssClass="cssTextBoxMandatory" MaxLength="60" />
                                <%-- Access Table Name Validation --%>
                                <asp:RequiredFieldValidator ID="rfvAccessTableNameNew" runat="server" ControlToValidate="txtAccessTableNameNew" ErrorMessage="Please enter Table Name" Display="None" Enabled="false" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceAccessTableNameNew" runat="Server" TargetControlID="rfvAccessTableNameNew" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
                            </td>
                            <td>
                                <asp:Label ID="lblAccessUserIDFieldTitle" runat="server" Text="User ID Field" />
                                <asp:TextBox ID="txtAccessUserIDFieldNew" runat="server" Text='<%# Bind("Access_UserIDField") %>' Width="73px" CssClass="cssTextBoxMandatory" MaxLength="60" />
                                <%-- Access User ID Validation --%>
                                <asp:RequiredFieldValidator ID="rfvAccessUserIDFieldNew" runat="server" ControlToValidate="txtAccessUserIDFieldNew" ErrorMessage="Please enter User ID Field" Display="None" Enabled="false" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceAccessUserIDFieldNew" runat="Server" TargetControlID="rfvAccessUserIDFieldNew" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
                            </td>
                            <td>
                                    <asp:Label ID="lblAccessStatusFieldTitle" runat="server" Text="Status Field" />
                                <asp:TextBox ID="txtAccessStatusFieldNew" runat="server" Text='<%# Bind("Access_StatusField") %>' Width="73px" CssClass="cssTextBoxMandatory" MaxLength="60" />
                                <%-- Access Status Validation --%>
                                <asp:RequiredFieldValidator ID="rfvAccessStatusFieldNew" runat="server" ControlToValidate="txtAccessStatusFieldNew" ErrorMessage="Please enter Status Field" Display="None" Enabled="false" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceAccessStatusFieldNew" runat="Server" TargetControlID="rfvAccessStatusFieldNew" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
                            </td>
                            <td>
                                <asp:Label ID="lblAccessStatusInactiveValueTitle" runat="server" Text="Status Inactive Value" Width="150px" />
                                <asp:TextBox ID="txtAccessStatusInactiveValueNew" runat="server" Text='<%# Bind("Access_StatusInactiveValue") %>' Width="63px" CssClass="cssTextBoxMandatory" MaxLength="30" />
                                <%-- Access Status Inactive Value Validation --%>
                                <asp:RequiredFieldValidator ID="rfvAccessStatusInactiveValueNew" runat="server" ControlToValidate="txtAccessStatusInactiveValueNew" ErrorMessage="Please enter Status Inactive Value" Display="None" Enabled="false" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceAccessStatusInactiveValueNew" runat="Server" TargetControlID="rfvAccessStatusInactiveValueNew" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
                            </td>
                            <td>
                                 <asp:Label ID="lblRemarkTitle" runat="server" Text="Remark" />
                                <asp:TextBox ID="txtRemarkNew" runat="server" Text='<%# Bind("Remark") %>' Width="103px" CssClass="cssTextBox" />
                            </td>
                            <td>
                                <asp:Label ID="lblNavigateUrlTitle" runat="server" Text="Navigate Url" />
                                <asp:TextBox ID="txtNavigateUrlNew" runat="server" Text='<%# Bind("Navigate_Url") %>' Width="120px" CssClass="cssTextBox" />
                            </td>
                            <td>
                                 <asp:Label ID="lblUserIDFormatTitle" runat="server" Text="User ID Format" Width="100px" />
                                <asp:DropDownList ID="lstUserIDFormatNew" runat="server" DataSourceID="dtsListUserIDFormat" DataTextField="Description" DataValueField="Code" Width="100px" CssClass="cssDropdownMandatory" />
                                <%-- Status Validation --%>
                                <asp:RequiredFieldValidator ID="rfvUserIDFormatNew" runat="server" ControlToValidate="lstUserIDFormatNew" ErrorMessage="Please Select Format" Display="None" Enabled="false" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceUserIDFormatNew" runat="Server" TargetControlID="rfvUserIDFormatNew" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
                            </td>
                            <td>
                                    <asp:Label ID="lblPasswordTypeTitle" runat="server" Text="password" />
                                <asp:DropDownList ID="lstPasswordTypeNew" runat="server" DataSourceID="dtsListPasswordType" DataTextField="Description" DataValueField="Code" Width="73px" CssClass="cssDropdownMandatory" />
                                <%-- Status Validation --%>
                                <asp:RequiredFieldValidator ID="rfvPasswordTypeNew" runat="server" ControlToValidate="lstPasswordTypeNew" ErrorMessage="Please Select Format" Display="None" Enabled="false" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vcePasswordTypeNew" runat="Server" TargetControlID="rfvUserIDFormatNew" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
                            </td>
                            <td>
                                 <asp:Label ID="lblStatusTitle" runat="server" Text="Status" />
                                <asp:DropDownList ID="lstStatusNew" runat="server" DataSourceID="dtsListStatus" DataTextField="Description" DataValueField="Code" Width="73px" CssClass="cssDropdownMandatory" />
                                <%-- Status Validation --%>
                                <asp:RequiredFieldValidator ID="rfvStatusNew" runat="server" ControlToValidate="lstStatusNew" ErrorMessage="Please Select Status" Display="None" Enabled="false" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceStatusNew" runat="Server" TargetControlID="rfvStatusNew" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
                            </td>
                            <td>
                                    <asp:Label ID="lblConditionTitle" runat="server" Text="Approval Condition" Width="100px"/>
                                <asp:DropDownList ID="lstConditionNew" runat="server" DataSourceID="dtsListCondition" DataTextField="Description" DataValueField="Code" Width="100px" CssClass="cssDropdownMandatory" />
                                <%-- Status Validation --%>
                                <asp:RequiredFieldValidator ID="rfvConditionNew" runat="server" ControlToValidate="lstConditionNew" ErrorMessage="Please Select COndition" Display="None" Enabled="false" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceConditionNew" runat="Server" TargetControlID="rfvConditionNew" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
                                <asp:CustomValidator ID="cvConditionApproverNew" runat="server" ErrorMessage="Please select approver" OnServerValidate="cvApproverConditionNew_OnServerValidate" Display="None" ControlToValidate="lstConditionNew" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceConditionApproverNew" runat="Server" TargetControlID="cvConditionApproverNew" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />

                            </td>
                            <td>
                                       <asp:Label ID="lblApprover1Title" runat="server" Text="Approver 1" />
                                <asp:DropDownList ID="lstApprover1New" runat="server" DataSourceID="dtsListUser" DataTextField="User_Name" DataValueField="User_ID" Width="103px" CssClass="cssDropdown" />
                            </td>
                            <td>
                                   <asp:Label ID="lblApprover2Title" runat="server" Text="Approver 2" />
                                <asp:DropDownList ID="lstApprover2New" runat="server" DataSourceID="dtsListUser" DataTextField="User_Name" DataValueField="User_ID" Width="103px" CssClass="cssDropdown" />
                                <asp:CustomValidator ID="cvApproverNew" runat="server" ErrorMessage="Approver 1 and 2 cannot be assigned to the same user" OnServerValidate="cvApproverNew_OnServerValidate" Display="None" ControlToValidate="lstApprover2New" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceApprover" runat="Server" TargetControlID="cvApproverNew" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />

                            </td>
                              <td>
                                     <asp:Label ID="lblEMSApiTokenURL" runat="server" Text="EMSApiTokenURL" />
                                    <asp:TextBox ID="txtEMSApiTokenURL" runat="server" Text='<%# Bind("EMS_Api_Token_URL") %>'></asp:TextBox>
                            </td>
                             <td>
                                   <asp:Label ID="lblEMSApiURL" runat="server" Text="EMSApiURL" />
                             <asp:TextBox ID="txtEMSApiURL" runat="server" Text='<%# Bind("EMS_Api_URL") %>'></asp:TextBox>
                            </td>
                             <td>
                                   <asp:Label ID="lblEMSApiClientId" runat="server" Text="EMSApiClientId" />
                                <asp:TextBox ID="txtEMSApiClientId" runat="server" Text='<%# Bind("EMS_Api_Client_Id") %>'></asp:TextBox>
                                </td>
                             <td>
                                         <asp:Label ID="lblEMSApiClientSecret" runat="server" Text="EMSApiClientSecret" />
                              <asp:TextBox ID="txtEMSApiClientSecret" runat="server" Text='<%# Bind("EMS_Api_Client_Secret") %>'></asp:TextBox>
                            </td>
                             <td>
                                       <asp:Label ID="lblEMSProjectId" runat="server" Text="EMSProjectId" />
                              <asp:TextBox ID="txtEMSProjectId" runat="server" Text='<%# Bind("EMS_Project_Id") %>'></asp:TextBox>
                            </td>
                             <td>
                                     <asp:Label ID="lblEMSProjectCode" runat="server" Text="EMSProjectCode" />
                             <asp:TextBox ID="txtEMSProjectCode" runat="server" Text='<%# Bind("EMS_Project_Code") %>'></asp:TextBox>
                            </td>


                          
                        </tr>
                    </table>
                </asp:Panel>
            </div>


            <!-- ErrorAddServer -->
            <asp:Button runat="server" ID="btnPopupErrorAddServer" Style="display: none" />
            <ajaxToolkit:ModalPopupExtender ID="mpeErrorAddServer" runat="server" TargetControlID="btnPopupErrorAddServer" PopupControlID="pnlErrorAddServer" CancelControlID="btnErrorAddServerOK" BackgroundCssClass="cssPopupModalBackground" />

            <asp:Panel ID="pnlErrorAddServer" runat="server" CssClass="cssModalPopup" Style="display: none">
                <table style="width: 100%; text-align: left">
                    <tr>
                        <td style="width: 50px">
                            <asp:Image ID="Image1" runat="server" ImageUrl="~/images/icons/iconInformation.gif" /></td>
                        <td>
                            <asp:Label runat="server" ID="lblErrorAddServer" Text="Information" /></td>
                    </tr>
                </table>
                .............................................................................................................................
            <br />
                <br />
                <center>
                    <asp:Literal runat="server" ID="litErrorAddServer" Text="Error in Inserting / Updating Server" />
                </center>
                <div style="text-align: center;">
                    <br>
                    <br>
                    <asp:Button ID="btnErrorAddServerOK" runat="server" Text="OK" CssClass="cssButton" CausesValidation="false" />
                </div>
            </asp:Panel>


        </ContentTemplate>
        <%--<Triggers>
    <asp:AsyncPostBackTrigger ControlID="btnSearchServer" EventName="Click" />
  </Triggers>--%>
    </asp:UpdatePanel>
    
                      <asp:UpdateProgress ID="UpdateProgress2" DynamicLayout="true" runat="server" AssociatedUpdatePanelID="udpServer">
                        <ProgressTemplate>
                            <div class="progress">
                                    <div class="master-overlay" style="display:block;">
                                        <div class="overlay__inner">
                                            <div class="overlay__content"><span class="spinner"></span></div>
                                        </div>
                                    </div>
                            </div>
                        </ProgressTemplate>
                      </asp:UpdateProgress>


    <%-- animation --%>
    <%--  <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="udpServer">
  <Animations>
    <OnUpdating>
      <Sequence><HideAction AnimationTarget="imgSpinner" visible="true" /><Parallel Duration="0.1"><FadeOut MinimumOpacity=".5" /></Parallel></Sequence>
    </OnUpdating>
    <OnUpdated>
      <Sequence><Parallel Duration="0.1"><FadeIn MinimumOpacity=".5" /></Parallel><HideAction AnimationTarget="imgSpinner" /></Sequence>
    </OnUpdated>
  </Animations>                
  </ajaxToolkit:UpdatePanelAnimationExtender>--%>
</asp:Content>


