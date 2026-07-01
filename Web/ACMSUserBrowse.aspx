<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="ACMSUserBrowse.aspx.vb" Inherits="ACMSUserBrowse" ValidateRequest="false"%>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" Runat="Server">
 <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select user --%>
  <asp:ObjectDataSource ID="dtsUsers" runat="server" TypeName="ACMSManager" DataObjectTypeName="ACMS" SelectMethod="GetUsers" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode"       QueryStringField="t"    Type="String" />
      <asp:ControlParameter ControlID="txtSearchUserID"       Name="rStrUserID"       Type="String" />
      <asp:ControlParameter ControlID="txtSearchUserName"     Name="rStrUserName"     Type="String" />
      <asp:ControlParameter ControlID="txtSearchEmail"        Name="rStrEmail"        Type="String"  />
      <asp:ControlParameter ControlID="txtSearchDepartment"   Name="rStrDepartment"   Type="String"  />
      <asp:ControlParameter ControlID="txtSearchUserGroup"    Name="rStrUserGroup"    Type="String"  />
      <asp:ControlParameter ControlID="lstSearchStatus"       Name="rStrDeleted"     Type="String" PropertyName="SelectedValue" />
      <asp:ControlParameter ControlID="lstSourceTableType"    Name="rStrSourceTableType" Type="String" PropertyName="SelectedValue" />
      <asp:Parameter                                      Name="rObjMessage"  Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>
  
  <asp:ObjectDataSource ID="dtsUserListStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSYESNO" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <asp:HiddenField ID="txtSourceTable" runat="server" />
  <asp:Label ID="lblPageTitle" runat="server" Text="Browse" CssClass="cssScreenTitle"/><br>
  <asp:Label ID="lblSystemCompanyName" runat="server" Text="Text"/>
  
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
        <td style="width:150px"><asp:Label ID="lblUserName" runat="server" Text="User Name"/></td>
        <td style="width:350px"><asp:TextBox ID="txtSearchUserName" runat="server" class="cssTextBox" Width="300px" MaxLength="200" /></td>        
        <td></td>
        <td></td>
        <td style="width:30px"> &nbsp;</td>
      </tr>
      <tr>
        <td><asp:Label ID="lblDepartment" runat="server" Text="Department"/></td>
        <td><asp:TextBox ID="txtSearchDepartment" runat="server" class="cssTextBox" Width="300px" MaxLength="100" /></td>
        <td></td>
        <td><asp:Label ID="lblEmail" runat="server" Text="Email"/></td>
        <td><asp:TextBox ID="txtSearchEmail" runat="server" class="cssTextBox" Width="300px" MaxLength="100" /></td>
        <td></td>
        <td></td>
        <td style="width:30px"> &nbsp;</td>
      </tr>  
      <tr>
        <td><asp:Label ID="lblUserGroup" runat="server" Text="User Group"/></td>
        <td><asp:TextBox ID="txtSearchUserGroup" runat="server" class="cssTextBox" Width="300px" MaxLength="200" /></td>
        <td></td>
        <td><asp:Label ID="lblDeleted" runat="server" Text="Deleted"/></td>
        <td><asp:DropDownList ID="lstSearchStatus" runat="server" DataSourceID="dtsUserListStatus" DataTextField="Description" DataValueField="Code" Width="300px" class="cssDropdown" /></td>
        <td></td>
        <td><asp:Button ID="btnSearchUser" runat="server" Text="Search"  OnClick="btnSearchUser_Click" class="cssButton" /></td>
        <td></td>
      </tr>    
      </table>    
    </div>
  </asp:Panel>
  
  <br />

  <%-- buttons --%>
  <table  cellpadding="0px" cellspacing="0px" style="margin-bottom:5px">
    <tr style="height:30px">
      <td style="width:100%; vertical-align:bottom"></td>
      <td style="text-align:right" >
        <asp:Button ID="btnUserGroup" runat="server" Text="User Group" OnClick="btnUserGroup_Click" class="cssButtonMid" />        
      </td> 
      <td style="width:10px;"> &nbsp;</td>
      <td style="text-align:right">
        <asp:Button ID="btnAddNewUser" runat="server" Text="Add New" OnClick="btnAddNewUser_Click" class="cssButton" Style="display: none"  />        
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
                  CssClass="table table-bordered table-condensed table-hover" 
                  HeaderStyle-CssClass="cssGridViewHeader" 
                  RowStyle-CssClass="cssGridViewRow"
                  AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                  PagerStyle-CssClass="cssGridPager"
                  EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">            
      <Columns>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="User_ID,System_Code,Source_Table_Type" DataNavigateUrlFormatString="~/ACMSUserEntry.aspx?id={0}&t={1}&sourceTable={2}" DataTextField="User_ID"     HeaderText="User ID"     ControlStyle-Width="100px"  SortExpression="User_ID"     HeaderStyle-HorizontalAlign="Left"/>               
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="User_ID,System_Code,Source_Table_Type" DataNavigateUrlFormatString="~/ACMSUserEntry.aspx?id={0}&t={1}&sourceTable={2}" DataTextField="User_Name"   HeaderText="User Name ▲" ControlStyle-Width="200px" SortExpression="User_Name"   HeaderStyle-HorizontalAlign="Left"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="User_ID,System_Code,Source_Table_Type" DataNavigateUrlFormatString="~/ACMSUserEntry.aspx?id={0}&t={1}&sourceTable={2}" DataTextField="Email"       HeaderText="Email"      ControlStyle-Width="200px"  SortExpression="Email" HeaderStyle-HorizontalAlign="Left"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="User_ID,System_Code,Source_Table_Type" DataNavigateUrlFormatString="~/ACMSUserEntry.aspx?id={0}&t={1}&sourceTable={2}" DataTextField="Department"       HeaderText="Department"      ControlStyle-Width="100px"  SortExpression="Department" HeaderStyle-HorizontalAlign="Left"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="User_ID,System_Code,Source_Table_Type" DataNavigateUrlFormatString="~/ACMSUserEntry.aspx?id={0}&t={1}&sourceTable={2}" DataTextField="User_Group_Name"       HeaderText="User Group"      ControlStyle-Width="100px"  SortExpression="User_Group" HeaderStyle-HorizontalAlign="Left"/>
        <asp:CheckBoxField  DataField="Deleted"     HeaderText="Deleted"      HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Center" ControlStyle-Width="50px" />
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="User_ID,System_Code,Source_Table_Type" DataNavigateUrlFormatString="~/ACMSUserEntry.aspx?id={0}&t={1}&sourceTable={2}" DataTextField="Approval_Status_Desc"       HeaderText="Approval Status"      ControlStyle-Width="80px"  SortExpression="" HeaderStyle-HorizontalAlign="Left"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="User_ID,System_Code,Source_Table_Type" DataNavigateUrlFormatString="~/ACMSUserEntry.aspx?id={0}&t={1}&sourceTable={2}" DataTextField="Approver1_Remark"       HeaderText="Approval Remark"      ControlStyle-Width="170px"  SortExpression="" HeaderStyle-HorizontalAlign="Left"/>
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



