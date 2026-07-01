<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeFile="ServerBrowse.aspx.vb" Inherits="ServerBrowse" ValidateRequest="false"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" Runat="Server">

 <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select Server --%>
  <asp:ObjectDataSource ID="dtsServers" runat="server" TypeName="SystemAccessManager" DataObjectTypeName="SystemAccess" SelectMethod="GetServers" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:ControlParameter ControlID="txtSearchSystemDesc" Name="rStrSystemDescription"  Type="String" />
      <asp:ControlParameter ControlID="txtSearchDatabase"   Name="rStrConnDatabaseName"   Type="String" />
      <asp:ControlParameter ControlID="txtSearchServer"     Name="rStrConnServerName"     Type="String" />
      <asp:ControlParameter ControlID="lstSearchStatus"     Name="rStrStatus"             Type="String" PropertyName="SelectedValue" />
      <asp:Parameter                                        Name="rObjMessage"            Type="Object" Direction="ReturnValue" />
      <asp:Parameter        DefaultValue=""                 Name="rStrApprover1_By"       Type="String" />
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

         <%-- buttons --%>
 <div class="buttons"> 
        <asp:Label ID="lblPageTitle" runat="server" Text="Browse" CssClass="cssScreenTitle"/>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server" >
            <ContentTemplate>
                <asp:Button ID="btnUpdateConnStatus" runat="server" Text="Update Conn Status" OnClick="btnUpdateConnStatus_Click" class="cssButtonSemiLong" CausesValidation="false" /> 
                <asp:Button ID="btnAddNewServer" runat="server" Text="Add New" OnClick="btnAddNewServer_Click" class="cssButton" CausesValidation="false" />                
            </ContentTemplate>  
        </asp:UpdatePanel> 
 </div>
        <br><br>
     
  <%-- search --%>
  <asp:Panel ID="Panel1" runat="server" CssClass="cssSearchPanel" BorderWidth="1">
    <div class="cssSearchPanelDiv">
      <table class ="cssSearchPanelTitle">
      <tr>
        <td><asp:Label runat="server" ID="lblSearchPanel" Text="Search Panel" Font-Bold="true"/></td>
        <td></td>
        <td><asp:Image ID="imgSpinner" runat="server" ImageUrl="~/Images/spinner.gif" style="display:none" /></td>
      </tr>
      </table>               
      <table style="margin-top:10px">
      <tr>
        <td style="width:150px"><asp:Label ID="lblSearchSystemDesc" runat="server" Text="System Desc" /></td>
        <td style="width:350px"><asp:TextBox ID="txtSearchSystemDesc" runat="server" class="cssTextBox" Width="300px" MaxLength="80" /></td>
        <td style="width:30px"></td>
        <td style="width:150px"><asp:Label ID="lblSearchDatabase" runat="server" Text="Database"/></td>
        <td style="width:350px"><asp:TextBox ID="txtSearchDatabase" runat="server" class="cssTextBox" Width="300px" MaxLength="80" /></td>
        <td style="width:30px"></td>
        <td></td>
        <td style="width:10px"> &nbsp;</td>
      </tr>
      <tr>
        <td><asp:Label ID="lblSearchServer" runat="server" Text="Server"/></td>
        <td><asp:TextBox ID="txtSearchServer" runat="server" class="cssTextBox" Width="300px" MaxLength="80" /></td>
        <td></td>
        <td><asp:Label ID="lblSearchStatus" runat="server" Text="Status"/></td>
        <td><asp:DropDownList ID="lstSearchStatus" runat="server" DataSourceID="dtsListStatus" DataTextField="Description" DataValueField="Code" Width="304px" class="cssDropdown" /></td>
        <td></td>
        <td><asp:Button ID="btnSearchServer" runat="server" Text="Search"  OnClick="btnSearchServer_Click" class="cssButton" /></td>
        <td></td>
      </tr>      
      </table>    
    </div>
  </asp:Panel>
  
  <br />
    <asp:UpdatePanel ID="udpServerButton" runat="server" >
  <ContentTemplate> 


  <%-- buttons  
  <table cellpadding="0px" cellspacing="0px" style="margin-bottom:5px">
  <tr style="height:30px">
    <td style="width:100%; vertical-align:bottom"></td>
    <td style="text-align:right">
      <asp:Button ID="btnUpdateConnStatus" runat="server" Text="Update Conn Status" OnClick="btnUpdateConnStatus_Click" class="cssButtonLong" CausesValidation="false" />        
    </td>
    <td style="width:10px; text-align:center">&nbsp;</td>
    <td style="text-align:right">
      <asp:Button ID="btnAddNewServer" runat="server" Text="Add New" OnClick="btnAddNewServer_Click" class="cssButton" CausesValidation="false" />        
    </td>
    <td style="width:100px; text-align:center">      
    </td>
  </tr>
  </table>--%>
    </ContentTemplate>
    </asp:UpdatePanel>
  <%-- grid --%>
  <asp:UpdatePanel ID="udpServer" runat="server" >
  <ContentTemplate> 
   <div style="overflow:auto;">
    <UserDefined:CustomGridview id="gvwServer" runat="server" 
                  DataSourceID="dtsServers" 
                  CellPadding="4"  
                  PagerSettings-Position="Top"                   
                  GridLines="Both" 
                  AllowPaging="True" 
                  PageSize="10"
                  DataKeyNames="System_Code" 
                  AllowSorting="true"
                  EmptyDataText="There is no record found"                                           
                  AutoGenerateColumns="false"                                                                                 
                  CssClass="cssGridView" 
                  HeaderStyle-CssClass="cssGridViewHeader" 
                  RowStyle-CssClass="cssGridViewRow"
                  AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                  PagerStyle-CssClass="cssGridPager"
                  EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">            
      <Columns>
        <asp:TemplateField HeaderText="Sys Desc" SortExpression="System_Description" ItemStyle-Width ="100px">
          <EditItemTemplate >
              <asp:TextBox ID="txtSystemDesc"         runat="server"  Text='<%# Bind("System_Description") %>'          Width="100px" class="cssTextBoxMandatory" MaxLength ="80" />
              <asp:HiddenField ID="txtSystemCode"      runat="server"  Value='<%# Bind("System_Code") %>'/>
              <asp:HiddenField ID="txtCompanyCode"      runat="server"  Value='<%# Bind("Company_Code") %>'/>
              <%-- System Description Validation --%>
              <asp:RequiredFieldValidator ID="rfvSystemDesc" runat="server" ControlToValidate="txtSystemDesc" ErrorMessage="Please enter System Description" Display="None" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vceSystemDesc" runat="Server" TargetControlID="rfvSystemDesc"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </EditItemTemplate>
          <ItemTemplate >
              <asp:HyperLink ID="hlSystemDesc" Target="_self" runat ="server" navigateurl='<%# String.Format("~/ServerEntry.aspx?id={0}", Eval("System_Code")) %>' text='<%# Eval("System_Description")%>'  Width="100px" Visible='<%# Not CBool(IsInEditMode) %>' ToolTip='<%# "Created By: " & Eval("Created_ByName") & VbCrLf & "Creation Date: " & Eval("Creation_Date") & VbCrLf & "Last Updated By: " & Eval("LastUpdated_ByName") & VbCrLf & "Last Updated Date: " & Eval("LastUpdated_Date") %>'/> 
              <asp:HiddenField ID="txtSystemCode"      runat="server"  Value='<%# Bind("System_Code") %>'/>
              <asp:HiddenField ID="txtCompanyCode"      runat="server"  Value='<%# Bind("Company_Code") %>'/>
              <asp:TextBox ID="txtSystemDesc"         runat="server"  Text='<%# Bind("System_Description") %>'     Width="100px"    class="cssTextBoxMandatory" MaxLength ="80" Visible='<%# IsInEditMode %>'/>
              <%-- System Description Validation --%>
              <asp:RequiredFieldValidator ID="rfvSystemDesc" runat="server" ControlToValidate="txtSystemDesc" ErrorMessage="Please enter System Description" Display="None" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vceSystemDesc" runat="Server" TargetControlID="rfvSystemDesc"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="Company" SortExpression="System_CompanyName" ItemStyle-Width ="70px">
          <EditItemTemplate >
              <asp:TextBox ID="txtSystemCompany"         runat="server"  Text='<%# Bind("System_CompanyName") %>'          Width="70px" class="cssTextBoxMandatory" MaxLength ="80" />
              <%-- System Company Validation --%>
              <asp:RequiredFieldValidator ID="rfvSystemCompany" runat="server" ControlToValidate="txtSystemCompany" ErrorMessage="Please enter Company Name" Display="None" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vceSystemCompany" runat="Server" TargetControlID="rfvSystemCompany"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </EditItemTemplate>
          <ItemTemplate >
              <asp:HyperLink ID="hlSystemCompany" Target="_self" runat ="server" navigateurl='<%# String.Format("~/ServerEntry.aspx?id={0}", Eval("System_Code")) %>' text='<%# Eval("System_CompanyName")%>'  Width="70px" Visible='<%# Not CBool(IsInEditMode) %>' ToolTip='<%# "Created By: " & Eval("Created_ByName") & VbCrLf & "Creation Date: " & Eval("Creation_Date") & VbCrLf & "Last Updated By: " & Eval("LastUpdated_ByName") & VbCrLf & "Last Updated Date: " & Eval("LastUpdated_Date") %>'/> 
              <asp:TextBox ID="txtSystemCompany"         runat="server"  Text='<%# Bind("System_CompanyName") %>'     Width="70px"    class="cssTextBoxMandatory" MaxLength ="80" Visible='<%# IsInEditMode %>'/>
              <%-- System Company Validation --%>
              <asp:RequiredFieldValidator ID="rfvSystemCompany" runat="server" ControlToValidate="txtSystemCompany" ErrorMessage="Please enter Company Name" Display="None" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vceSystemCompany" runat="Server" TargetControlID="rfvSystemCompany"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="Server" SortExpression="Conn_ServerName" ItemStyle-Width ="90px">
          <EditItemTemplate >
              <asp:TextBox ID="txtConnServer"         runat="server"  Text='<%# Bind("Conn_ServerName") %>'          Width="90px" class="cssTextBoxMandatory" MaxLength ="80" />
              <%-- Conn Server Validation --%>
              <asp:RequiredFieldValidator ID="rfvConnServer" runat="server" ControlToValidate="txtConnServer" ErrorMessage="Please enter Server Name" Display="None" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vceConnServer" runat="Server" TargetControlID="rfvConnServer"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </EditItemTemplate>
          <ItemTemplate >
              <asp:HyperLink ID="hlConnServer" Target="_self" runat ="server" navigateurl='<%# String.Format("~/ServerEntry.aspx?id={0}", Eval("System_Code")) %>' text='<%# Eval("Conn_ServerName")%>'  Width="90px" Visible='<%# Not CBool(IsInEditMode) %>' ToolTip='<%# "Created By: " & Eval("Created_ByName") & VbCrLf & "Creation Date: " & Eval("Creation_Date") & VbCrLf & "Last Updated By: " & Eval("LastUpdated_ByName") & VbCrLf & "Last Updated Date: " & Eval("LastUpdated_Date") %>'/> 
              <asp:TextBox ID="txtConnServer"         runat="server"  Text='<%# Bind("Conn_ServerName") %>'     Width="90px"    class="cssTextBoxMandatory" MaxLength ="80" Visible='<%# IsInEditMode %>'/>
              <%-- Conn Server Validation --%>
              <asp:RequiredFieldValidator ID="rfvConnServer" runat="server" ControlToValidate="txtConnServer" ErrorMessage="Please enter Server Name" Display="None" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vceConnServer" runat="Server" TargetControlID="rfvConnServer"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="Database" SortExpression="Conn_DatabaseName" ItemStyle-Width ="80px">
          <EditItemTemplate >
              <asp:TextBox ID="txtConnDatabase"         runat="server"  Text='<%# Bind("Conn_DatabaseName") %>'          Width="80px" class="cssTextBoxMandatory" MaxLength ="80" />
              <%-- Conn Database Validation --%>
              <asp:RequiredFieldValidator ID="rfvConnDatabase" runat="server" ControlToValidate="txtConnDatabase" ErrorMessage="Please enter Database Name" Display="None" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vceConnDatabase" runat="Server" TargetControlID="rfvConnDatabase"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </EditItemTemplate>
          <ItemTemplate >
              <asp:HyperLink ID="hlConnDatabase" Target="_self" runat ="server" navigateurl='<%# String.Format("~/ServerEntry.aspx?id={0}", Eval("System_Code")) %>' text='<%# Eval("Conn_DatabaseName")%>'  Width="80px" Visible='<%# Not CBool(IsInEditMode) %>' ToolTip='<%# "Created By: " & Eval("Created_ByName") & VbCrLf & "Creation Date: " & Eval("Creation_Date") & VbCrLf & "Last Updated By: " & Eval("LastUpdated_ByName") & VbCrLf & "Last Updated Date: " & Eval("LastUpdated_Date") %>'/> 
              <asp:TextBox ID="txtConnDatabase"         runat="server"  Text='<%# Bind("Conn_DatabaseName") %>'     Width="80px"    class="cssTextBoxMandatory" MaxLength ="80" Visible='<%# IsInEditMode %>'/>
              <%-- Conn Database Validation --%>
              <asp:RequiredFieldValidator ID="rfvConnDatabase" runat="server" ControlToValidate="txtConnDatabase" ErrorMessage="Please enter Database Name" Display="None" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vceConnDatabase" runat="Server" TargetControlID="rfvConnDatabase"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="Conn User ID" SortExpression="Conn_UserID" ItemStyle-Width ="80px">
          <EditItemTemplate >
              <asp:TextBox ID="txtConnUserID"         runat="server"  Text='<%# Bind("Conn_UserID") %>'          Width="80px" class="cssTextBoxMandatory" MaxLength ="30" />
              <%-- Conn User ID Validation --%>
              <asp:RequiredFieldValidator ID="rfvConnUserID" runat="server" ControlToValidate="txtConnUserID" ErrorMessage="Please enter Connection user ID" Display="None" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vceConnUserID" runat="Server" TargetControlID="rfvConnUserID"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </EditItemTemplate>
          <ItemTemplate >
              <asp:HyperLink ID="hlConnUserID" Target="_self" runat ="server" navigateurl='<%# String.Format("~/ServerEntry.aspx?id={0}", Eval("System_Code")) %>' Text='<%# Eval("Conn_UserID")%>'  Width="80px" Visible='<%# Not CBool(IsInEditMode) %>' ToolTip='<%# "Created By: " & Eval("Created_ByName") & VbCrLf & "Creation Date: " & Eval("Creation_Date") & VbCrLf & "Last Updated By: " & Eval("LastUpdated_ByName") & VbCrLf & "Last Updated Date: " & Eval("LastUpdated_Date") %>'/> 
              <asp:TextBox ID="txtConnUserID"         runat="server"  Text='<%# Bind("Conn_UserID") %>'     Width="80px"    class="cssTextBoxMandatory" MaxLength ="30" Visible='<%# IsInEditMode %>'/>
              <%-- Conn User ID Validation --%>
              <asp:RequiredFieldValidator ID="rfvConnUserID" runat="server" ControlToValidate="txtConnUserID" ErrorMessage="Please enter Connection user ID" Display="None" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vceConnUserID" runat="Server" TargetControlID="rfvConnUserID"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="Conn Password" ItemStyle-Width ="70px">
          <EditItemTemplate >
              <asp:HiddenField ID="hidPassword"      runat="server"  Value='<%# Bind("Conn_Password") %>'/>
              <asp:TextBox ID="txtConnPassword"         runat="server"  Text='<%# Bind("Conn_Password") %>'          Width="70px" class="cssTextBoxMandatory" MaxLength ="30"  TextMode="Password" />
              <%-- Conn Password Validation --%>
              <%--<asp:RequiredFieldValidator ID="rfvConnPassword" runat="server" ControlToValidate="txtConnPassword" ErrorMessage="Please enter Connection Password" Display="None" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vceConnPassword" runat="Server" TargetControlID="rfvConnPassword"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />--%>
          </EditItemTemplate>
          <ItemTemplate >
              <asp:HiddenField ID="hidPassword"      runat="server"  Value='<%# Bind("Conn_Password") %>'/>
              <asp:TextBox ID="txtConnPasswordReadOnly"     runat="server" Text='<%# Bind("Conn_Password") %>'  Width="70px" Enabled="false" class="cssTextBoxReadOnly" Visible='<%# Not CBool(IsInEditMode) %>' TextMode="Password" ToolTip='<%# "Created By: " & Eval("Created_ByName") & VbCrLf & "Creation Date: " & Eval("Creation_Date") & VbCrLf & "Last Updated By: " & Eval("LastUpdated_ByName") & VbCrLf & "Last Updated Date: " & Eval("LastUpdated_Date") %>'/>
              <asp:TextBox ID="txtConnPassword"         runat="server"  Text='<%# Bind("Conn_Password") %>'     Width="70px"    class="cssTextBoxMandatory" MaxLength ="30" Visible='<%# IsInEditMode %>' TextMode="Password"/>
              <%-- Conn Password Validation --%>
              <%--<asp:RequiredFieldValidator ID="rfvConnPassword" runat="server" ControlToValidate="txtConnPassword" ErrorMessage="Please enter Connection Password" Display="None" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vceConnPassword" runat="Server" TargetControlID="rfvConnPassword"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />--%>
          </ItemTemplate>
        </asp:TemplateField> 
         <asp:TemplateField HeaderText="Table Name" SortExpression="Access_TableName" ItemStyle-Width ="70px">
          <EditItemTemplate >
              <asp:TextBox ID="txtAccessTableName"         runat="server"  Text='<%# Bind("Access_TableName") %>'          Width="70px" class="cssTextBoxMandatory" MaxLength ="60" />
              <%-- Access Table Name Validation --%>
              <asp:RequiredFieldValidator ID="rfvAccessTableName" runat="server" ControlToValidate="txtAccessTableName" ErrorMessage="Please enter Table Name" Display="None" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vceAccessTableName" runat="Server" TargetControlID="rfvAccessTableName"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </EditItemTemplate>
          <ItemTemplate >
              <asp:HyperLink ID="hlAccessTableName" Target="_self" runat ="server" navigateurl='<%# String.Format("~/ServerEntry.aspx?id={0}", Eval("System_Code")) %>' Text='<%# Eval("Access_TableName")%>'  Width="70px" Visible='<%# Not CBool(IsInEditMode) %>' ToolTip='<%# "Created By: " & Eval("Created_ByName") & VbCrLf & "Creation Date: " & Eval("Creation_Date") & VbCrLf & "Last Updated By: " & Eval("LastUpdated_ByName") & VbCrLf & "Last Updated Date: " & Eval("LastUpdated_Date") %>'/> 
              <asp:TextBox ID="txtAccessTableName"         runat="server"  Text='<%# Bind("Access_TableName") %>'     Width="70px"    class="cssTextBoxMandatory" MaxLength ="60" Visible='<%# IsInEditMode %>'/>
              <%-- Access Table Name Validation --%>
              <asp:RequiredFieldValidator ID="rfvAccessTableName" runat="server" ControlToValidate="txtAccessTableName" ErrorMessage="Please enter Table Name" Display="None" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vceAccessTableName" runat="Server" TargetControlID="rfvAccessTableName"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="User ID Field" SortExpression="Access_UserIDField" ItemStyle-Width ="70px">
          <EditItemTemplate >
              <asp:TextBox ID="txtAccessUserIDField"         runat="server"  Text='<%# Bind("Access_UserIDField") %>'          Width="70px" class="cssTextBoxMandatory" MaxLength ="60" />
              <%-- Access User ID Validation --%>
              <asp:RequiredFieldValidator ID="rfvAccessUserIDField" runat="server" ControlToValidate="txtAccessUserIDField" ErrorMessage="Please enter User ID Field" Display="None" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vceAccessUserIDField" runat="Server" TargetControlID="rfvAccessUserIDField"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </EditItemTemplate>
          <ItemTemplate >
              <asp:HyperLink ID="hlAccessUserIDField" Target="_self" runat ="server" navigateurl='<%# String.Format("~/ServerEntry.aspx?id={0}", Eval("System_Code")) %>' Text='<%# Eval("Access_UserIDField")%>'  Width="70px" Visible='<%# Not CBool(IsInEditMode) %>' ToolTip='<%# "Created By: " & Eval("Created_ByName") & VbCrLf & "Creation Date: " & Eval("Creation_Date") & VbCrLf & "Last Updated By: " & Eval("LastUpdated_ByName") & VbCrLf & "Last Updated Date: " & Eval("LastUpdated_Date") %>'/> 
              <asp:TextBox ID="txtAccessUserIDField"         runat="server"  Text='<%# Bind("Access_UserIDField") %>'     Width="70px"    class="cssTextBoxMandatory" MaxLength ="60" Visible='<%# IsInEditMode %>'/>
              <%-- Access User ID Validation --%>
              <asp:RequiredFieldValidator ID="rfvAccessUserIDField" runat="server" ControlToValidate="txtAccessUserIDField" ErrorMessage="Please enter User ID Field" Display="None" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vceAccessUserIDField" runat="Server" TargetControlID="rfvAccessUserIDField"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </ItemTemplate>
        </asp:TemplateField> 
          <asp:TemplateField HeaderText="Status Field" SortExpression="Access_StatusField" ItemStyle-Width ="70px">
          <EditItemTemplate >
              <asp:TextBox ID="txtAccessStatusField"         runat="server"  Text='<%# Bind("Access_StatusField") %>'          Width="70px" class="cssTextBoxMandatory" MaxLength ="60" />
              <%-- Access Status Validation --%>
              <asp:RequiredFieldValidator ID="rfvAccessStatusField" runat="server" ControlToValidate="txtAccessStatusField" ErrorMessage="Please enter Status Field" Display="None" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vceAccessStatusField" runat="Server" TargetControlID="rfvAccessStatusField"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </EditItemTemplate>
          <ItemTemplate >
              <asp:HyperLink ID="hlAccessUserStatusField" Target="_self" runat ="server" navigateurl='<%# String.Format("~/ServerEntry.aspx?id={0}", Eval("System_Code")) %>' Text='<%# Eval("Access_StatusField")%>'  Width="70px" Visible='<%# Not CBool(IsInEditMode) %>' ToolTip='<%# "Created By: " & Eval("Created_ByName") & VbCrLf & "Creation Date: " & Eval("Creation_Date") & VbCrLf & "Last Updated By: " & Eval("LastUpdated_ByName") & VbCrLf & "Last Updated Date: " & Eval("LastUpdated_Date") %>'/> 
              <asp:TextBox ID="txtAccessStatusField"         runat="server"  Text='<%# Bind("Access_StatusField") %>'     Width="70px"    class="cssTextBoxMandatory" MaxLength ="60" Visible='<%# IsInEditMode %>'/>
              <%-- Access Status Validation --%>
              <asp:RequiredFieldValidator ID="rfvAccessStatusField" runat="server" ControlToValidate="txtAccessStatusField" ErrorMessage="Please enter Status Field" Display="None" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vceAccessStatusField" runat="Server" TargetControlID="rfvAccessStatusField"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="Status Inactive Value" SortExpression="Access_StatusInactiveValue" ItemStyle-Width ="60px">
          <EditItemTemplate >
              <asp:TextBox ID="txtAccessStatusInactiveValue"         runat="server"  Text='<%# Bind("Access_StatusInactiveValue") %>'          Width="60px" class="cssTextBoxMandatory" MaxLength ="30" />
              <%-- Access Status Inactive Value Validation --%>
              <asp:RequiredFieldValidator ID="rfvAccessStatusInactiveValue" runat="server" ControlToValidate="txtAccessStatusInactiveValue" ErrorMessage="Please enter Status Inactive Value" Display="None" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vceAccessStatusInactiveValue" runat="Server" TargetControlID="rfvAccessStatusInactiveValue"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </EditItemTemplate>
          <ItemTemplate >
              <asp:HyperLink ID="hlAccessStatusInactiveValue" Target="_self" runat ="server" navigateurl='<%# String.Format("~/ServerEntry.aspx?id={0}", Eval("System_Code")) %>' Text='<%# Eval("Access_StatusInactiveValue")%>'  Width="60px" Visible='<%# Not CBool(IsInEditMode) %>' ToolTip='<%# "Created By: " & Eval("Created_ByName") & VbCrLf & "Creation Date: " & Eval("Creation_Date") & VbCrLf & "Last Updated By: " & Eval("LastUpdated_ByName") & VbCrLf & "Last Updated Date: " & Eval("LastUpdated_Date") %>'/> 
              <asp:TextBox ID="txtAccessStatusInactiveValue"         runat="server"  Text='<%# Bind("Access_StatusInactiveValue") %>'     Width="60px"    class="cssTextBoxMandatory" MaxLength ="30" Visible='<%# IsInEditMode %>'/>
              <%-- Access Status Inactive Value Validation --%>
              <asp:RequiredFieldValidator ID="rfvAccessStatusInactiveValue" runat="server" ControlToValidate="txtAccessStatusInactiveValue" ErrorMessage="Please enter Status Inactive Value" Display="None" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vceAccessStatusInactiveValue" runat="Server" TargetControlID="rfvAccessStatusInactiveValue"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </ItemTemplate>
        </asp:TemplateField> 
         <asp:TemplateField HeaderText="Remark" ItemStyle-Width ="100px">
          <EditItemTemplate >
              <asp:TextBox ID="txtRemark"         runat="server"  Text='<%# Bind("Remark") %>'           class="cssTextBox"  Width="100px"/>
              <%-- RemarkValidation --%>
          </EditItemTemplate>
          <ItemTemplate >
              <asp:HyperLink ID="hlRemark" Target="_self" runat ="server" navigateurl='<%# String.Format("~/ServerEntry.aspx?id={0}", Eval("System_Code")) %>' Text='<%# Eval("Remark")%>'  Width="100px" Visible='<%# Not CBool(IsInEditMode) %>' ToolTip='<%# "Created By: " & Eval("Created_ByName") & VbCrLf & "Creation Date: " & Eval("Creation_Date") & VbCrLf & "Last Updated By: " & Eval("LastUpdated_ByName") & VbCrLf & "Last Updated Date: " & Eval("LastUpdated_Date") %>'/> 
              <asp:TextBox ID="txtRemark"         runat="server"  Text='<%# Bind("Remark") %>'        class="cssTextBox" Width="100px" Visible='<%# IsInEditMode %>'/>
              <%-- Remark Validation --%>
          </ItemTemplate>
        </asp:TemplateField> 
         <asp:TemplateField HeaderText="Navigate Url" ItemStyle-Width ="120px" SortExpression="Navigate_Url" >
          <EditItemTemplate >
              <asp:TextBox ID="txtNavigateUrl"         runat="server"  Text='<%# Bind("Navigate_Url") %>'           class="cssTextBox"  Width="120px"/>
              <%-- RemarkValidation --%>
          </EditItemTemplate>
          <ItemTemplate >
              <asp:HyperLink ID="hlNavigateUrl" Target="_self" runat ="server" navigateurl='<%# String.Format("~/ServerEntry.aspx?id={0}", Eval("System_Code")) %>' Text='<%# Eval("Navigate_Url")%>'  Width="120px" Visible='<%# Not CBool(IsInEditMode) %>' ToolTip='<%# "Created By: " & Eval("Created_ByName") & VbCrLf & "Creation Date: " & Eval("Creation_Date") & VbCrLf & "Last Updated By: " & Eval("LastUpdated_ByName") & VbCrLf & "Last Updated Date: " & Eval("LastUpdated_Date") %>'/> 
              <asp:TextBox ID="txtNavigateUrl"         runat="server"  Text='<%# Bind("Navigate_Url") %>'        class="cssTextBox" Width="120px" Visible='<%# IsInEditMode %>'/>
              <%-- Remark Validation --%>
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="User ID Format" SortExpression="UserID_Format" ItemStyle-Width ="70px">
          <EditItemTemplate >
              <asp:DropDownList ID="lstUserIDFormat" runat="server" DataSourceID="dtsListUserIDFormat" DataTextField="Description" DataValueField="Code" Width="65px" class="cssDropdownMandatory" SelectedValue='<%# Bind("UserID_Format") %>'   />
              <%-- Status Validation --%>
              <asp:RequiredFieldValidator ID="rfvUserIDFormat" runat="server" ControlToValidate="lstUserIDFormat" ErrorMessage="Please Select Format" Display="None"/>
              <ajaxToolkit:ValidatorCalloutExtender ID="vceUserIDFormat" runat="Server" TargetControlID="rfvUserIDFormat"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </EditItemTemplate>
          <ItemTemplate >
              <asp:HyperLink ID="hlUserIDFormat" Target="_self" runat ="server" navigateurl='<%# String.Format("~/ServerEntry.aspx?id={0}", Eval("System_Code")) %>' Text='<%# Eval("UserID_Format_Desc")%>'  Width="65px" Visible='<%# Not CBool(IsInEditMode) %>' ToolTip='<%# "Created By: " & Eval("Created_ByName") & VbCrLf & "Creation Date: " & Eval("Creation_Date") & VbCrLf & "Last Updated By: " & Eval("LastUpdated_ByName") & VbCrLf & "Last Updated Date: " & Eval("LastUpdated_Date") %>'/> 
              <asp:DropDownList ID="lstUserIDFormat" runat="server" DataSourceID="dtsListUserIDFormat" DataTextField="Description" Width="65px" DataValueField="Code"  class="cssDropdownMandatory" SelectedValue='<%# Bind("UserID_Format") %>'   Visible='<%# IsInEditMode %>'/>
              <%-- Status Validation --%>
              <asp:RequiredFieldValidator ID="rfvUserIDFormat" runat="server" ControlToValidate="lstUserIDFormat" ErrorMessage="Please Select Format" Display="None" Enabled='<%# IsInEditMode %>'/>
              <ajaxToolkit:ValidatorCalloutExtender ID="vceUserIDFormat" runat="Server" TargetControlID="rfvUserIDFormat"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="Password Type" SortExpression="Password_Type" ItemStyle-Width ="70px">
          <EditItemTemplate >
              <asp:DropDownList ID="lstPasswordType" runat="server" DataSourceID="dtsListPasswordType" DataTextField="Description" DataValueField="Code" Width="65px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Password_Type") %>'   />
              <%-- Status Validation --%>
              <asp:RequiredFieldValidator ID="rfvPasswordType" runat="server" ControlToValidate="lstPasswordType" ErrorMessage="Please Select Type" Display="None"/>
              <ajaxToolkit:ValidatorCalloutExtender ID="vcePasswordType" runat="Server" TargetControlID="rfvPasswordType"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </EditItemTemplate>
          <ItemTemplate >
              <asp:HyperLink ID="hlPasswordType" Target="_self" runat ="server" navigateurl='<%# String.Format("~/ServerEntry.aspx?id={0}", Eval("System_Code")) %>' Text='<%# Eval("Password_Type_Desc")%>'  Width="65px" Visible='<%# Not CBool(IsInEditMode) %>' ToolTip='<%# "Created By: " & Eval("Created_ByName") & VbCrLf & "Creation Date: " & Eval("Creation_Date") & VbCrLf & "Last Updated By: " & Eval("LastUpdated_ByName") & VbCrLf & "Last Updated Date: " & Eval("LastUpdated_Date") %>'/> 
              <asp:DropDownList ID="lstPasswordType" runat="server" DataSourceID="dtsListPasswordType" DataTextField="Description" Width="65px" DataValueField="Code"  class="cssDropdownMandatory" SelectedValue='<%# Bind("Password_Type") %>'   Visible='<%# IsInEditMode %>'/>
              <%-- Status Validation --%>
              <asp:RequiredFieldValidator ID="rfvPasswordType" runat="server" ControlToValidate="lstPasswordType" ErrorMessage="Please Select Type" Display="None" Enabled='<%# IsInEditMode %>'/>
              <ajaxToolkit:ValidatorCalloutExtender ID="vcePasswordType" runat="Server" TargetControlID="rfvPasswordType"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Status" SortExpression="Status" ItemStyle-Width ="70px">
          <EditItemTemplate >
              <asp:DropDownList ID="lstStatus" runat="server" DataSourceID="dtsListStatus" DataTextField="Description" DataValueField="Code" Width="65px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Status") %>'   />
              <%-- Status Validation --%>
              <asp:RequiredFieldValidator ID="rfvStatus" runat="server" ControlToValidate="lstStatus" ErrorMessage="Please Select Status" Display="None"/>
              <ajaxToolkit:ValidatorCalloutExtender ID="vceStatus" runat="Server" TargetControlID="rfvStatus"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </EditItemTemplate>
          <ItemTemplate >
              <asp:HyperLink ID="hlStatus" Target="_self" runat ="server" navigateurl='<%# String.Format("~/ServerEntry.aspx?id={0}", Eval("System_Code")) %>' Text='<%# Eval("Status_Description")%>'  Width="65px" Visible='<%# Not CBool(IsInEditMode) %>' ToolTip='<%# "Created By: " & Eval("Created_ByName") & VbCrLf & "Creation Date: " & Eval("Creation_Date") & VbCrLf & "Last Updated By: " & Eval("LastUpdated_ByName") & VbCrLf & "Last Updated Date: " & Eval("LastUpdated_Date") %>'/> 
              <asp:DropDownList ID="lstStatus" runat="server" DataSourceID="dtsListStatus" DataTextField="Description" Width="65px" DataValueField="Code"  class="cssDropdownMandatory" SelectedValue='<%# Bind("Status") %>'   Visible='<%# IsInEditMode %>'/>
              <%-- Status Validation --%>
              <asp:RequiredFieldValidator ID="rfvStatus" runat="server" ControlToValidate="lstStatus" ErrorMessage="Please Select Status" Display="None" Enabled='<%# IsInEditMode %>'/>
              <ajaxToolkit:ValidatorCalloutExtender ID="vceStatus" runat="Server" TargetControlID="rfvStatus"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="Approval Condition" SortExpression="Approval_Condition" ItemStyle-Width ="90px">
          <EditItemTemplate >
              <asp:DropDownList ID="lstCondition" runat="server" DataSourceID="dtsListCondition" DataTextField="Description" DataValueField="Code" Width="90px" class="cssDropdownMandatory" SelectedValue='<%# Bind("ApprovalCondition_Code") %>'   />
              <%-- condition Validation --%>
              <asp:RequiredFieldValidator ID="rfvCondition" runat="server" ControlToValidate="lstCondition" ErrorMessage="Please Select Condition" Display="None"/>
              <ajaxToolkit:ValidatorCalloutExtender ID="vceCondition" runat="Server" TargetControlID="rfvCondition"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
              <asp:CustomValidator ID="cvConditionApprover" runat="server" ErrorMessage="Please select approver"  OnServerValidate="cvApproverCondition_OnServerValidate" Display="None" ControlToValidate="lstCondition" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vceConditionApprover2" runat="Server" TargetControlID="cvConditionApprover" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
              <asp:CustomValidator ID="cvApprover" runat="server" ErrorMessage="Approver 1 and 2 cannot be assigned to the same user"  OnServerValidate="cvApprover_OnServerValidate" Display="None" ControlToValidate="lstCondition" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vceApprover2" runat="Server" TargetControlID="cvApprover" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
   
          </EditItemTemplate>
          <ItemTemplate >
              <asp:HyperLink ID="hlCondition" Target="_self" runat ="server" navigateurl='<%# String.Format("~/ServerEntry.aspx?id={0}", Eval("System_Code")) %>' Text='<%# Eval("ApprovalCondition_Description")%>'  Width="90px" Visible='<%# Not CBool(IsInEditMode) %>' ToolTip='<%# "Created By: " & Eval("Created_ByName") & VbCrLf & "Creation Date: " & Eval("Creation_Date") & VbCrLf & "Last Updated By: " & Eval("LastUpdated_ByName") & VbCrLf & "Last Updated Date: " & Eval("LastUpdated_Date") %>'/> 
              <asp:DropDownList ID="lstCondition" runat="server" DataSourceID="dtsListCondition" DataTextField="Description" DataValueField="Code"   Width="90px" class="cssDropdownMandatory" SelectedValue='<%# Bind("ApprovalCondition_Code") %>' Visible='<%# IsInEditMode %>'/>
              <%-- condition Validation --%>
              <asp:RequiredFieldValidator ID="rfvCondition" runat="server" ControlToValidate="lstCondition" ErrorMessage="Please Select Condition" Display="None" Enabled='<%# IsInEditMode %>'/>
              <ajaxToolkit:ValidatorCalloutExtender ID="vceCondition" runat="Server" TargetControlID="rfvCondition"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
              <asp:CustomValidator ID="cvConditionApproverMulti" runat="server" ErrorMessage="Please select approver"  OnServerValidate="cvApproverConditionMulti_OnServerValidate" Display="None" ControlToValidate="lstCondition" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vceConditionApproverMulti2" runat="Server" TargetControlID="cvConditionApproverMulti" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
              <asp:CustomValidator ID="cvApproverMulti" runat="server" ErrorMessage="Approver 1 and 2 cannot be assigned to the same user"  OnServerValidate="cvApproverMulti_OnServerValidate" Display="None" ControlToValidate="lstCondition" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vceApproverMulti2" runat="Server" TargetControlID="cvApproverMulti" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
    
          </ItemTemplate>
        </asp:TemplateField> 
         <asp:TemplateField HeaderText="Approver 1" SortExpression="Approver1" ItemStyle-Width ="100px">
          <EditItemTemplate >
              <asp:DropDownList ID="lstApprover1" runat="server" DataSourceID="dtsListUser" DataTextField="User_Name" DataValueField="User_ID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Approver1_By") %>'   />
          </EditItemTemplate>
          <ItemTemplate >
              <asp:HyperLink ID="hlApproverName1" Target="_self" runat ="server" navigateurl='<%# String.Format("~/ServerEntry.aspx?id={0}", Eval("System_Code")) %>' Text='<%# Eval("Approver1_ByName")%>'  Width="100px" Visible='<%# Not CBool(IsInEditMode) %>' ToolTip='<%# "Created By: " & Eval("Created_ByName") & VbCrLf & "Creation Date: " & Eval("Creation_Date") & VbCrLf & "Last Updated By: " & Eval("LastUpdated_ByName") & VbCrLf & "Last Updated Date: " & Eval("LastUpdated_Date") %>'/> 
              <asp:HiddenField ID="txtApproverID1"      runat="server"  Value='<%# Bind("Approver1_By") %>'/>
              <asp:DropDownList ID="lstApprover1" runat="server" DataSourceID="dtsListUser" DataTextField="User_Name" DataValueField="User_ID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Approver1_By") %>'  Visible='<%# IsInEditMode %>' />
           </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Approver 2" SortExpression="Approver2" ItemStyle-Width ="100px">
          <EditItemTemplate >
              <asp:DropDownList ID="lstApprover2" runat="server" DataSourceID="dtsListUser" DataTextField="User_Name" DataValueField="User_ID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Approver2_By") %>'   />
          </EditItemTemplate>
          <ItemTemplate >
              <asp:HyperLink    ID="hlApproverName2" Target="_self" runat ="server" navigateurl='<%# String.Format("~/ServerEntry.aspx?id={0}", Eval("System_Code")) %>' Text='<%# Eval("Approver2_ByName")%>'  Width="100px" Visible='<%# Not CBool(IsInEditMode) %>' ToolTip='<%# "Created By: " & Eval("Created_ByName") & VbCrLf & "Creation Date: " & Eval("Creation_Date") & VbCrLf & "Last Updated By: " & Eval("LastUpdated_ByName") & VbCrLf & "Last Updated Date: " & Eval("LastUpdated_Date") %>'/> 
              <asp:HiddenField  ID="txtApproverID2"      runat="server"  Value='<%# Bind("Approver2_By") %>'/>
              <asp:DropDownList ID="lstApprover2" runat="server" DataSourceID="dtsListUser" DataTextField="User_Name" DataValueField="User_ID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Approver2_By") %>'  Visible='<%# IsInEditMode %>'/>
         </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="Conn Status" ItemStyle-Width ="40px">
          <EditItemTemplate >
              <asp:Label       ID="lblConnStatus"     runat="server" Text='<%# Bind("Conn_Status") %>' ToolTip='<%# "Created By: " & Eval("Created_ByName") & VbCrLf & "Creation Date: " & Eval("Creation_Date") & VbCrLf & "Last Updated By: " & Eval("LastUpdated_ByName") & VbCrLf & "Last Updated Date: " & Eval("LastUpdated_Date") %>'/>
          </EditItemTemplate>
          <ItemTemplate >
              <asp:Label       ID="lblConnStatus"     runat="server" Text='<%# Bind("Conn_Status") %>'  ToolTip='<%# "Created By: " & Eval("Created_ByName") & VbCrLf & "Creation Date: " & Eval("Creation_Date") & VbCrLf & "Last Updated By: " & Eval("LastUpdated_ByName") & VbCrLf & "Last Updated Date: " & Eval("LastUpdated_Date") %>'/>
          </ItemTemplate>
        </asp:TemplateField> 
       <asp:TemplateField HeaderText="" ItemStyle-Width="60px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
          <HeaderTemplate >
            <asp:ImageButton ID = "btnMultiEdit"    runat="server"  ImageUrl="~/images/gridview/edit.png"     CommandName="Edit"    OnClick ="btnMultiEdit_Click"   Visible='<%# Not CBool(IsInEditMode) %>' />
            <asp:ImageButton ID = "btnMultiUpdate"  runat="server"  ImageUrl="~/images/gridview/ok.png"       CommandName="Update"  OnClick ="btnMultiUpdate_Click" Visible='<%# CBool(IsInEditMode) %>'  />
            <asp:ImageButton ID = "btnMultiCancel"  runat="server"  ImageUrl="~/images/gridview/cancel.png"   CommandName="Cancel"  OnClick ="btnMultiCancel_Click" Visible='<%# CBool(IsInEditMode) %>'  />
            
          </HeaderTemplate>
          <EditItemTemplate>
              <asp:ImageButton ID = "btnUpdate" runat="server"  ImageUrl="~/images/gridview/ok.png" CommandName="Update" OnClick ="btnUpdate_Click"   />
              <asp:ImageButton ID = "btnCancel" runat="server"  ImageUrl="~/images/gridview/cancel.png" CommandName="Cancel" CausesValidation="false"/>
          </EditItemTemplate>
          <ItemTemplate >
              <asp:ImageButton ID = "btnEdit"   runat="server"  ImageUrl="~/images/gridview/edit.png"   CommandName="Edit"  Visible='<%# Not CBool(IsInEditMode) %>' />
          </ItemTemplate>
        </asp:TemplateField> 
      </Columns>  
    </UserDefined:CustomGridview>
          <asp:Panel ID="pnlAddNewServerTitle" runat="server" Visible = "false" >
        <table>
          <tr>
            <td class="cssLabel" style="width: 105px"><asp:label ID="lblSystemDescTitle" runat="server" Text="Sys Desc"/></td>
            <td class="cssLabel" style="width: 75px"><asp:label ID="lblSystemCompanyTitle" runat="server" Text="Company"/></td>
            <td class="cssLabel" style="width: 95px"><asp:label ID="lblConnServerTitle" runat="server" Text="Server"/></td>
            <td class="cssLabel" style="width: 85px"><asp:label ID="lblConnDatabaseTitle" runat="server" Text="Database"/></td>
            <td class="cssLabel" style="width: 75px"><asp:label ID="lblConnUserIDTitle" runat="server" Text="Conn User ID"/></td>
            <td class="cssLabel" style="width: 73px"><asp:label ID="lblConnPasswordTitle" runat="server" Text="Conn Password"/></td>
            <td class="cssLabel" style="width: 75px"><asp:label ID="lblAccessTableNameTitle" runat="server" Text="Table Name"/></td>
            <td class="cssLabel" style="width: 70px"><asp:label ID="lblAccessUserIDFieldTitle" runat="server" Text="User ID Field"/></td>
            <td class="cssLabel" style="width: 70px"><asp:label ID="lblAccessStatusFieldTitle" runat="server" Text="Status Field"/></td>
            <td class="cssLabel" style="width: 65px"><asp:label ID="lblAccessStatusInactiveValueTitle" runat="server" Text="Status Inactive Value"/></td>
            <td class="cssLabel" style="width: 103px"><asp:label ID="lblRemarkTitle" runat="server" Text="Remark"/></td>
            <td class="cssLabel" style="width: 123px"><asp:label ID="lblNavigateUrlTitle" runat="server" Text="Navigate Url"/></td>
            <td class="cssLabel" style="width: 74px"><asp:label ID="lblUserIDFormatTitle" runat="server" Text="User ID Format"/></td>
            <td class="cssLabel" style="width: 74px"><asp:label ID="lblPasswordTypeTitle" runat="server" Text="password"/></td>
            <td class="cssLabel" style="width: 74px"><asp:label ID="lblStatusTitle" runat="server" Text="Status"/></td>
            <td class="cssLabel" style="width: 94px"><asp:label ID="lblConditionTitle" runat="server" Text="Approval Condition"/></td>
            <td class="cssLabel" style="width: 104px"><asp:label ID="lblApprover1Title" runat="server" Text="Approver 1"/></td>
            <td class="cssLabel" style="width: 104px"><asp:label ID="lblApprover2Title" runat="server" Text="Approver 2"/></td>
          </tr>
        </table>
      </asp:Panel>
      <asp:Panel ID="pnlAddNewServer" runat="server" Visible = "false"  >
     <%-- <table style="padding-top:2px;padding-bottom: 2px;padding-left: 4px;padding-right: 4px;" >--%>
     <table>
      <tr>
        <td style="width: 103px">
          <asp:TextBox ID="txtSystemDescNew"         runat="server"  Text='<%# Bind("System_Description") %>'          Width="100px" class="cssTextBoxMandatory" MaxLength ="80" />
          <%-- System Description Validation --%>
          
          <asp:RequiredFieldValidator ID="rfvSystemDescNew" runat="server" ControlToValidate="txtSystemDescNew" ErrorMessage="Please enter System Description" Display="None"  Enabled = "false" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceSystemDescNew" runat="Server" TargetControlID="rfvSystemDescNew"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
        </td>
        <td style="width: 70px">
          <asp:TextBox ID="txtSystemCompanyNew"         runat="server"  Text='<%# Bind("System_CompanyName") %>'          Width="72px" class="cssTextBoxMandatory" MaxLength ="80" />
          <%-- System Company Validation --%>
          <asp:RequiredFieldValidator ID="rfvSystemCompanyNew" runat="server" ControlToValidate="txtSystemCompanyNew" ErrorMessage="Please enter Company" Display="None"  Enabled = "false" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceSystemCompanyNew" runat="Server" TargetControlID="rfvSystemCompanyNew"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
        </td>
        <td style="width: 93px">
          <asp:TextBox ID="txtConnServerNew"         runat="server"  Text='<%# Bind("Conn_ServerName") %>'          Width="93px" class="cssTextBoxMandatory" MaxLength ="80" />
          <%-- Conn Server Validation --%>
          <asp:RequiredFieldValidator ID="rfvConnServerNew" runat="server" ControlToValidate="txtConnServerNew" ErrorMessage="Please enter Server Name" Display="None"  Enabled = "false" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceConnServerNew" runat="Server" TargetControlID="rfvConnServerNew"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
        </td>
        <td style="width: 83px">
          <asp:TextBox ID="txtConnDatabaseNew"         runat="server"  Text='<%# Bind("Conn_DatabaseName") %>'          Width="83px" class="cssTextBoxMandatory" MaxLength ="80" />
          <%-- Conn Database Validation --%>
          <asp:RequiredFieldValidator ID="rfvConnDatabaseNew" runat="server" ControlToValidate="txtConnDatabaseNew" ErrorMessage="Please enter Database Name" Display="None"  Enabled = "false" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceConnDatabaseNew" runat="Server" TargetControlID="rfvConnDatabaseNew"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
        </td>
        <td style="width: 83px">
          <asp:TextBox ID="txtConnUserIDNew"         runat="server"  Text='<%# Bind("Conn_UserID") %>'          Width="83px" class="cssTextBoxMandatory" MaxLength ="30" />
          <%-- Conn User ID Validation --%>
          <asp:RequiredFieldValidator ID="rfvConnUserIDNew" runat="server" ControlToValidate="txtConnUserIDNew" ErrorMessage="Please enter Connection User ID" Display="None"  Enabled = "false" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceConnUserIDNew" runat="Server" TargetControlID="rfvConnUserIDNew"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
        </td>
        <td style="width: 78px">
          <asp:TextBox ID="txtConnPasswordNew"         runat="server"  Text='<%# Bind("Conn_Password") %>'          Width="78px" class="cssTextBoxMandatory" MaxLength ="30"  TextMode="Password" />
          <%-- Conn Password Validation --%>
          <asp:RequiredFieldValidator ID="rfvConnPasswordNew" runat="server" ControlToValidate="txtConnPasswordNew" ErrorMessage="Please enter Connection Password" Display="None"  Enabled = "false" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceConnPasswordNew" runat="Server" TargetControlID="rfvConnPasswordNew"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
        </td>
        <td style="width: 73px">
          <asp:TextBox ID="txtAccessTableNameNew"         runat="server"  Text='<%# Bind("Access_TableName") %>'          Width="73px" class="cssTextBoxMandatory" MaxLength ="60" />
          <%-- Access Table Name Validation --%>
          <asp:RequiredFieldValidator ID="rfvAccessTableNameNew" runat="server" ControlToValidate="txtAccessTableNameNew" ErrorMessage="Please enter Table Name" Display="None"  Enabled = "false" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceAccessTableNameNew" runat="Server" TargetControlID="rfvAccessTableNameNew"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
        </td>
        <td style="width: 73px">
          <asp:TextBox ID="txtAccessUserIDFieldNew"         runat="server"  Text='<%# Bind("Access_UserIDField") %>'          Width="73px" class="cssTextBoxMandatory" MaxLength ="60" />
          <%-- Access User ID Validation --%>
          <asp:RequiredFieldValidator ID="rfvAccessUserIDFieldNew" runat="server" ControlToValidate="txtAccessUserIDFieldNew" ErrorMessage="Please enter User ID Field" Display="None"  Enabled = "false" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceAccessUserIDFieldNew" runat="Server" TargetControlID="rfvAccessUserIDFieldNew"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
        </td>
        <td style="width: 73px">
          <asp:TextBox ID="txtAccessStatusFieldNew"         runat="server"  Text='<%# Bind("Access_StatusField") %>'          Width="73px" class="cssTextBoxMandatory" MaxLength ="60" />
          <%-- Access Status Validation --%>
          <asp:RequiredFieldValidator ID="rfvAccessStatusFieldNew" runat="server" ControlToValidate="txtAccessStatusFieldNew" ErrorMessage="Please enter Status Field" Display="None"  Enabled = "false" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceAccessStatusFieldNew" runat="Server" TargetControlID="rfvAccessStatusFieldNew"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
        </td>
        <td style="width: 63px">
          <asp:TextBox ID="txtAccessStatusInactiveValueNew"         runat="server"  Text='<%# Bind("Access_StatusInactiveValue") %>'          Width="63px" class="cssTextBoxMandatory" MaxLength ="30" />
          <%-- Access Status Inactive Value Validation --%>
          <asp:RequiredFieldValidator ID="rfvAccessStatusInactiveValueNew" runat="server" ControlToValidate="txtAccessStatusInactiveValueNew" ErrorMessage="Please enter Status Inactive Value" Display="None"  Enabled = "false" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceAccessStatusInactiveValueNew" runat="Server" TargetControlID="rfvAccessStatusInactiveValueNew"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
        </td>
        <td style="width: 103px">
          <asp:TextBox ID="txtRemarkNew"         runat="server"  Text='<%# Bind("Remark") %>'          Width="103px" class="cssTextBox"  />
        </td>
        <td style="width: 123px">
          <asp:TextBox ID="txtNavigateUrlNew"         runat="server"  Text='<%# Bind("Navigate_Url") %>'          Width="120px" class="cssTextBox"  />
        </td>
        <td style="width: 73px">
          <asp:DropDownList ID="lstUserIDFormat" runat="server" DataSourceID="dtsListUserIDFormat" DataTextField="Description" DataValueField="Code" Width="73px" class="cssDropdownMandatory"    />
          <%-- Status Validation --%>
          <asp:RequiredFieldValidator ID="rfvUserIDFormatNew" runat="server" ControlToValidate="lstUserIDFormat" ErrorMessage="Please Select Format" Display="None"  Enabled = "false" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceUserIDFormatNew" runat="Server" TargetControlID="rfvUserIDFormatNew"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
        </td>
        <td style="width: 73px">
          <asp:DropDownList ID="lstPasswordType" runat="server" DataSourceID="dtsListPasswordType" DataTextField="Description" DataValueField="Code" Width="73px" class="cssDropdownMandatory"    />
          <%-- Status Validation --%>
          <asp:RequiredFieldValidator ID="rfvPasswordTypeNew" runat="server" ControlToValidate="lstPasswordType" ErrorMessage="Please Select Format" Display="None"  Enabled = "false" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vcePasswordTypeNew" runat="Server" TargetControlID="rfvUserIDFormatNew"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
        </td>
        <td style="width: 73px">
          <asp:DropDownList ID="lstStatusNew" runat="server" DataSourceID="dtsListStatus" DataTextField="Description" DataValueField="Code" Width="73px" class="cssDropdownMandatory"    />
          <%-- Status Validation --%>
          <asp:RequiredFieldValidator ID="rfvStatusNew" runat="server" ControlToValidate="lstStatusNew" ErrorMessage="Please Select Status" Display="None"  Enabled = "false" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceStatusNew" runat="Server" TargetControlID="rfvStatusNew"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
        </td>
        <td style="width: 93px">
          <asp:DropDownList ID="lstConditionNew" runat="server" DataSourceID="dtsListCondition" DataTextField="Description" DataValueField="Code" Width="93px" class="cssDropdownMandatory"    />
          <%-- Status Validation --%>
          <asp:RequiredFieldValidator ID="rfvConditionNew" runat="server" ControlToValidate="lstConditionNew" ErrorMessage="Please Select COndition" Display="None"  Enabled = "false" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceConditionNew" runat="Server" TargetControlID="rfvConditionNew"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          <asp:CustomValidator ID="cvConditionApproverNew" runat="server" ErrorMessage="Please select approver"  OnServerValidate="cvApproverConditionNew_OnServerValidate" Display="None" ControlToValidate="lstConditionNew" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceConditionApproverNew" runat="Server" TargetControlID="cvConditionApproverNew" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
         
        </td>
        <td style="width: 103px">
          <asp:DropDownList ID="lstApprover1New" runat="server" DataSourceID="dtsListUser" DataTextField="User_Name" DataValueField="User_ID" Width="103px" class="cssDropdown"    />
        </td>
        <td style="width: 103px">
          <asp:DropDownList ID="lstApprover2New" runat="server" DataSourceID="dtsListUser" DataTextField="User_Name" DataValueField="User_ID" Width="103px" class="cssDropdown"  />
          <asp:CustomValidator ID="cvApproverNew" runat="server" ErrorMessage="Approver 1 and 2 cannot be assigned to the same user"  OnServerValidate="cvApproverNew_OnServerValidate" Display="None" ControlToValidate="lstApprover2New" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceApprover" runat="Server" TargetControlID="cvApproverNew" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
        
        </td>
        
        <td>
          <asp:ImageButton ID="btnAddNew" runat="server"    ImageUrl="~/images/gridview/add.png" OnClick="btnAddServer_Click"  />
          </td>
          <td>
          <asp:ImageButton ID="btnCancel" runat="server"    ImageUrl="~/images/gridview/cancel.png" OnClick ="btnCancelServer_Click" CausesValidation="false" />
        </td>
      </tr>
      </table>
      </asp:Panel>
           </div>
           
       
  <!-- ErrorAddServer -->
          <asp:Button runat="server" ID="btnPopupErrorAddServer" style="display: none" />
          <ajaxtoolkit:ModalPopupExtender ID="mpeErrorAddServer"  runat="server" TargetControlID="btnPopupErrorAddServer" PopupControlID="pnlErrorAddServer" CancelControlID="btnErrorAddServerOK" BackgroundCssClass="cssPopupModalBackground" />

          <asp:Panel ID="pnlErrorAddServer" runat="server" CssClass="cssModalPopup" Style="display: none">
            <table style="width:100%; text-align:left">
            <tr>
              <td style="width:50px"><asp:Image ID="Image1" runat="server" ImageUrl="~/images/icons/iconInformation.gif" /></td>
              <td><asp:Label runat="server" ID="lblErrorAddServer" Text="Information"/></td>
            </tr>
            </table>
            .............................................................................................................................
            <br /><br />
            <center>
              <asp:Literal runat="server" ID="litErrorAddServer" Text="Error in Inserting / Updating Server"/>
            </center>
            <div style="text-align: center;">
              <br><br>
              <asp:Button ID="btnErrorAddServerOK" runat="server" Text="OK" class="cssButton" CausesValidation="false"  />
            </div>
          </asp:Panel>          
                    
      
  </ContentTemplate>
  <%--<Triggers>
    <asp:AsyncPostBackTrigger ControlID="btnSearchServer" EventName="Click" />
  </Triggers>--%>
  </asp:UpdatePanel>    
 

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


