<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeFile="CFSUserBrowse.aspx.vb" Inherits="CFSUserBrowse" ValidateRequest="false"%>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" Runat="Server">
 <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select user --%>
  <asp:ObjectDataSource ID="dtsUsers" runat="server" TypeName="CFSManager" DataObjectTypeName="CFS" SelectMethod="GetUsers" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"   Type="String" />
      <asp:ControlParameter ControlID="txtSearchUserID"   Name="rStrUserID"   Type="String" />
      <asp:ControlParameter ControlID="txtSearchUserName" Name="rStrUserName" Type="String" />
      <asp:ControlParameter ControlID="txtSearchEmail"   Name="rStrEmail"   Type="String"  />
      <asp:ControlParameter ControlID="lstSearchStatus"   Name="rStrStatus"   Type="String" PropertyName="SelectedValue" />
      <%--<asp:ControlParameter ControlID="lstSearchNormalUser"   Name="rStrNormalUser"   Type="String" PropertyName="SelectedValue" />
      <asp:ControlParameter ControlID="lstSearchAdminRole"   Name="rStrAdminRole"   Type="String" PropertyName="SelectedValue" />
      <asp:ControlParameter ControlID="lstSearchLimitedAdmin"   Name="rStrLimitedAdmin"   Type="String" PropertyName="SelectedValue" />
      <asp:ControlParameter ControlID="lstSearchUserAccess"   Name="rStrUserAccessRole"   Type="String" PropertyName="SelectedValue" />
      <asp:ControlParameter ControlID="lstSearchViewOnly"   Name="rStrViewOnly"   Type="String" PropertyName="SelectedValue" />
      <asp:ControlParameter ControlID="lstSearchToDoList"   Name="rStrToDoList"   Type="String" PropertyName="SelectedValue" />
      <asp:ControlParameter ControlID="lstSearchBALess"   Name="rStrBALess"   Type="String" PropertyName="SelectedValue" />
      <asp:ControlParameter ControlID="lstSearchBAMore"   Name="rStrBAMore"   Type="String" PropertyName="SelectedValue" />--%>
      
      <asp:ControlParameter ControlID="lstSourceTableType"         Name="rStrSourceTableType" Type="String" PropertyName="SelectedValue" />
      <asp:Parameter                                      Name="rObjMessage"  Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>
  
  <asp:ObjectDataSource ID="dtsUserListStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSUSERHEADSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>  
    
  <asp:ObjectDataSource ID="dtsYesNoList" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSYESNO" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <asp:HiddenField ID="txtSourceTable" runat="server" />
  <asp:Label ID="lblPageTitle" runat="server" Text="Browse" CssClass="cssScreenTitle"/><br />
  <asp:Label ID="lblSystemCompanyName" runat="server" Text="Text" />
  
  <asp:Panel ID="pnlSummaryTop" runat="server">
  <table width="100%" cellpadding="0" cellspacing="0">
    <tr>
      <td></td>
      <td></td>
      <td align="right">
      <asp:Label ID="lblNotSent" runat="server" Text="Not Sent:" CssClass="cssLabelOK"/>
      <asp:Label ID="lblNotSentCount" runat="server" Text="" CssClass="cssLabelOK" Width="50px"/>

      </td>
    </tr>
    <tr>
       <td></td>
      <td></td>
      <td align="right">
        <asp:Label ID="lblPending" runat="server" Text="Pending:" CssClass="cssLabelPending"/>
        <asp:Label ID="lblPendingCount" runat="server" Text="" CssClass="cssLabelPending" Width="50px"/>
      </td>
    </tr>
     <tr>
     
      <td  style="width:160px"><asp:Label ID="lblViewUserList" runat="server" Text="View User List"/></td>
      <td style="width:400px" ><asp:DropDownList ID="lstSourceTableType" runat="server" Height="18px" Width="304px" class="cssDropdown" OnSelectedIndexChanged="lstSourceTableType_SelectedIndexChanged" AutoPostBack="true" >
      <asp:ListItem Value="" Text="Live"></asp:ListItem>
      <asp:ListItem Value="_Temp" Text="Temporary"></asp:ListItem>
      </asp:DropDownList>
      </td>
      <td align="right">
          <asp:Label ID="lblRejected" runat="server" Text="Rejected:" CssClass="cssLabelError"/>
          <asp:Label ID="lblRejectedCount" runat="server" Text="" CssClass="cssLabelError" Width="50px"/>
      </td>
    </tr>
  </table>
  </asp:Panel>
  <br />
  <br />
    
  <%-- search --%>
  <asp:Panel ID="Panel1" runat="server" CssClass="cssSearchPanel" BorderWidth="1">
    <div class="cssSearchPanelDiv">
      <table>
      <tr>
        <td><asp:Label runat="server" ID="lblSearchPanel" Text="Search Panel" Font-Bold="true"/></td>
        <td></td>
        <td><asp:Image ID="imgSpinner" runat="server" ImageUrl="~/Images/spinner.gif" style="display:none" /></td>
      </tr>
      </table>               
      <table style="margin-top:10px">
      <tr>
        <td style="width:150px"><asp:Label ID="lblUserID" runat="server" Text="User ID"/></td>
        <td style="width:350px"><asp:TextBox ID="txtSearchUserID" runat="server" class="cssTextBox" Width="300px" MaxLength="12" /></td>
        <td style="width:30px"></td>
        <td style="width:150px"><asp:Label ID="lblEmail" runat="server" Text="Email"/></td>
        <td style="width:350px"><asp:TextBox ID="txtSearchEmail" runat="server" class="cssTextBox" Width="300px" MaxLength="50" /></td>
        <td></td>
        <td></td>
        <td style="width:30px"> &nbsp;</td>
      </tr>
      <tr>
        <td><asp:Label ID="lblUserName" runat="server" Text="User Name"/></td>
        <td><asp:TextBox ID="txtSearchUserName" runat="server" class="cssTextBox" Width="300px" MaxLength="50" /></td>
        <td></td>
        <td><asp:Label ID="lblStatus" runat="server" Text="Status"/></td>
        <td><asp:DropDownList ID="lstSearchStatus" runat="server" DataSourceID="dtsUserListStatus" DataTextField="Description" DataValueField="Description" Width="300px" class="cssDropdown" /></td>
        <td></td>
        <td><asp:Button ID="btnSearchUser" runat="server" Text="Search"  OnClick="btnSearchUser_Click" class="cssButton" /></td>
        <td></td>
      </tr>    
      <%--<tr>
        <td><asp:Label ID="lblNormalUser" runat="server" Text="Normal User"/></td>
        <td><asp:DropDownList ID="lstSearchNormalUser" runat="server" DataSourceID="dtsYesNoList" DataTextField="Description" DataValueField="Code" Width="300px" class="cssDropdown" /></td>
        <td></td>
        <td><asp:Label ID="lblAdminRole" runat="server" Text="AdminRole"/></td>
        <td><asp:DropDownList ID="lstSearchAdminRole" runat="server" DataSourceID="dtsYesNoList" DataTextField="Description" DataValueField="Code" Width="300px" class="cssDropdown" /></td>
        <td></td>
        <td></td>
        <td></td>
      </tr>      
      <tr>
        <td><asp:Label ID="lblLimitedAdmin" runat="server" Text="Limited Admin"/></td>
        <td><asp:DropDownList ID="lstSearchLimitedAdmin" runat="server" DataSourceID="dtsYesNoList" DataTextField="Description" DataValueField="Code" Width="300px" class="cssDropdown" /></td>
        <td></td>
        <td><asp:Label ID="lblUserAccessRole" runat="server" Text="User Access Role"/></td>
        <td><asp:DropDownList ID="lstSearchUserAccess" runat="server" DataSourceID="dtsYesNoList" DataTextField="Description" DataValueField="Code" Width="300px" class="cssDropdown" /></td>
        <td></td>
        <td></td>
        <td></td>
      </tr>  
            <tr>
        <td><asp:Label ID="Label1" runat="server" Text="View Only (Operation)"/></td>
        <td><asp:DropDownList ID="lstSearchViewOnly" runat="server" DataSourceID="dtsYesNoList" DataTextField="Description" DataValueField="Code" Width="300px" class="cssDropdown" /></td>
        <td></td>
        <td><asp:Label ID="Label2" runat="server" Text="View To Do List"/></td>
        <td><asp:DropDownList ID="lstSearchToDoList" runat="server" DataSourceID="dtsYesNoList" DataTextField="Description" DataValueField="Code" Width="300px" class="cssDropdown" /></td>
        <td></td>
        <td></td>
        <td></td>
      </tr>   
            <tr>
        <td><asp:Label ID="Label3" runat="server" Text="Bank Charges > 10,000"/></td>
        <td><asp:DropDownList ID="lstSearchBALess" runat="server" DataSourceID="dtsYesNoList" DataTextField="Description" DataValueField="Code" Width="300px" class="cssDropdown" /></td>
        <td></td>
        <td><asp:Label ID="Label4" runat="server" Text="Bank Charges > 100,000"/></td>
        <td><asp:DropDownList ID="lstSearchBAMore" runat="server" DataSourceID="dtsYesNoList" DataTextField="Description" DataValueField="Code" Width="300px" class="cssDropdown" /></td>
        <td></td>
        <td></td>
        <td></td>
      </tr> --%>     
      </table>    
    </div>
  </asp:Panel>
  
  <br />

  <%-- buttons --%>
  <table  cellpadding="0px" cellspacing="0px" style="margin-bottom:5px">
    <tr style="height:30px">
      <td style="width:100%; vertical-align:bottom"></td>
      <td style="text-align:right">
        <asp:Button ID="btnAddNewUser" runat="server" Text="Add New" OnClick="btnAddNewUser_Click" class="cssButton" Style="display: none" />        
        </td>
        <td style="width:10px;"> &nbsp;</td>
        <td style="text-align:right">
        <asp:Button ID="btnClose" runat="server" Text="Close" OnClick="btnClose_Click" class="cssButton" />        
      </td>
    </tr>
  </table>
     
  <%-- grid --%>
  <asp:UpdatePanel ID="udpUser" runat="server">
  <ContentTemplate> 
      
    <UserDefined:CustomGridview id="gvwUser" runat="server" 
                  DataSourceID="dtsUsers" 
                  CellPadding="4"  
                  PagerSettings-Position="Top"                   
                  GridLines="Both" 
                  AllowPaging="True" 
                  PageSize="10"
                  DataKeyNames="User_ID" 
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
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="User_ID,System_Code,Source_Table_Type" DataNavigateUrlFormatString="~/CFSUserEntry.aspx?id={0}&t={1}&sourceTable={2}" DataTextField="User_ID"               HeaderText="User ID"          ControlStyle-Width="60px"  SortExpression="User_ID"     HeaderStyle-HorizontalAlign="Left"/>               
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="User_ID,System_Code,Source_Table_Type" DataNavigateUrlFormatString="~/CFSUserEntry.aspx?id={0}&t={1}&sourceTable={2}" DataTextField="User_Name"             HeaderText="User Name ▲"      ControlStyle-Width="150px" SortExpression="User_Name"   HeaderStyle-HorizontalAlign="Left"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="User_ID,System_Code,Source_Table_Type" DataNavigateUrlFormatString="~/CFSUserEntry.aspx?id={0}&t={1}&sourceTable={2}" DataTextField="Email"                 HeaderText="Email"            ControlStyle-Width="250px"  SortExpression="Email" HeaderStyle-HorizontalAlign="Left"/>
        <%--<asp:CheckBoxField  DataField="Normal_Role"     HeaderText="Normal User"      SortExpression="" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Center"  />
        <asp:CheckBoxField  DataField="Delete_Role"     HeaderText="Admin Role"      SortExpression="" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Center"  />
        <asp:CheckBoxField  DataField="Limited_Admin"     HeaderText="Limited Admin"      SortExpression="" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Center"  />
        <asp:CheckBoxField  DataField="Admin_Role"     HeaderText="User Access Role"      SortExpression="" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Center"  />
        <asp:CheckBoxField  DataField="View_Only"     HeaderText="View Only (Operation)"      SortExpression="" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Center"  />
        <asp:CheckBoxField  DataField="To_Do_List_Check"     HeaderText="View To Do List"      SortExpression="" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Center"  />
        <asp:CheckBoxField  DataField="Ba_Less"     HeaderText="Bank Charges > 10,000"      SortExpression="" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Center"  />
        <asp:CheckBoxField  DataField="Ba_More"     HeaderText="Bank Charges > 100,000"      SortExpression="" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Center"  />
       --%> <asp:HyperLinkField Target="_self" DataNavigateUrlFields="User_ID,System_Code,Source_Table_Type" DataNavigateUrlFormatString="~/CFSUserEntry.aspx?id={0}&t={1}&sourceTable={2}" DataTextField="Status_User"           HeaderText="Status"           ControlStyle-Width="60px"  SortExpression="Status" HeaderStyle-HorizontalAlign="Left"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="User_ID,System_Code,Source_Table_Type" DataNavigateUrlFormatString="~/CFSUserEntry.aspx?id={0}&t={1}&sourceTable={2}" DataTextField="Approval_Status_Desc"  HeaderText="Approval Status"  ControlStyle-Width="80px"  SortExpression="" HeaderStyle-HorizontalAlign="Left"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="User_ID,System_Code,Source_Table_Type" DataNavigateUrlFormatString="~/CFSUserEntry.aspx?id={0}&t={1}&sourceTable={2}" DataTextField="Approver1_Remark"      HeaderText="Approval Remark"  ControlStyle-Width="160px"  SortExpression="" HeaderStyle-HorizontalAlign="Left"/>
      </Columns>  
    </UserDefined:CustomGridview>
        
  </ContentTemplate>
  <Triggers>
    <asp:AsyncPostBackTrigger ControlID="btnSearchUser" EventName="Click" />
  </Triggers>
  </asp:UpdatePanel>              

  <%-- animation --%>
  <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="udpUser">
  <Animations>
    <OnUpdating>
      <Sequence><HideAction AnimationTarget="imgSpinner" visible="true" /><Parallel Duration="0.1"><FadeOut MinimumOpacity=".5" /></Parallel></Sequence>
    </OnUpdating>
    <OnUpdated>
      <Sequence><Parallel Duration="0.1"><FadeIn MinimumOpacity=".5" /></Parallel><HideAction AnimationTarget="imgSpinner" /></Sequence>
    </OnUpdated>
  </Animations>                
  </ajaxToolkit:UpdatePanelAnimationExtender>
  
</asp:Content>



