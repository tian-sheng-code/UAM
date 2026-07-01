<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/CommonMasterPage.master" CodeBehind="SharePointMasterAccessRightBrowse.aspx.vb" Inherits="SharePointMasterAccessRightBrowse" ValidateRequest="false" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select master --%>
  <asp:ObjectDataSource ID="dtsMasterAccessRights" runat="server" TypeName="SharePointManager" DataObjectTypeName="SharePoint" SelectMethod="GetMasterAccessRights" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:QueryStringParameter  Name="rStrSystemCode"       QueryStringField="t"   Type="String" />
      <asp:ControlParameter ControlID="txtSearchCode"        Name="rStrCode"        Type="String" />
      <asp:ControlParameter ControlID="txtSearchDescription" Name="rStrDescription" Type="String" />
      <asp:ControlParameter ControlID="lstSearchGroup"      Name="rStrGroupCode"      Type="String" PropertyName="SelectedValue" />
      <asp:ControlParameter ControlID="lstSearchStatus"      Name="rStrStatus"      Type="String" PropertyName="SelectedValue" />
      <asp:Parameter                                         Name="rObjMessage"     Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>

 <asp:ObjectDataSource ID="dtsMasterGroupList" runat="server" SelectMethod="GetMasterGroupList" TypeName="SharePointManager">
    <SelectParameters>
        <asp:QueryStringParameter  Name="rStrSystemCode"       QueryStringField="t"   Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsMasterStatusList" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSMASTERSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <asp:HiddenField ID="txtSourceTable" runat="server" />
  
  <asp:Label ID="lblPageTitle" runat="server" Text="Detail" CssClass="cssScreenTitle"/>
  <asp:Label ID="lblSystemCompanyName" runat="server" Text="Text" Visible="false" /><br /><br />
  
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
        <td style="width:150px"><asp:Label ID="lblCode" runat="server" Text="Code"/></td>
        <td style="width:350px">
          <asp:TextBox ID="txtSearchCode" runat="server" cssclass="cssTextBox" Width="300px" MaxLength="0" />
        </td>
        <td style="width:30px"></td>
        <td style="width:150px"></td>
        <td style="width:350px"></td>
        <td style="width:10px"></td>
        <td></td>
      </tr>
      <tr>
        <td style="width:100px"><asp:Label ID="lblDescription" runat="server" Text="Description"/></td>
        <td><asp:TextBox ID="txtSearchDescription" runat="server" cssclass="cssTextBox" Width="300px" MaxLength="0" /></td>
        <td></td>
        <td><asp:Label ID="lblStatus" runat="server" Text="Status"/></td>
        <td><asp:DropDownList ID="lstSearchStatus" runat="server" DataSourceID="dtsMasterStatusList" DataTextField="Description" DataValueField="Code" Width="304px" cssclass="cssDropdown" /></td>
        <td></td>
        <td></td>
      </tr>  
      <tr>
        <td style="width:100px"><asp:Label ID="lblGroup" runat="server" Text="Group"/></td>
        <td><asp:DropDownList ID="lstSearchGroup" runat="server" DataSourceID="dtsMasterGroupList" DataTextField="Description" DataValueField="Code" Width="304px" cssclass="cssDropdown" /></td>
        <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td><asp:Button ID="btnSearchMaster" runat="server" Text="Search"  OnClick="btnSearchMaster_Click" cssclass="cssButton" /></td>
      </tr>                
      </table>    
    </div>
  </asp:Panel>
  
  <br />
  
  <%-- buttons --%>
  <table cellpadding="0px" cellspacing="0px" style="margin-bottom:5px">
  <tr style="height:30px">
    <td style="width:100%; vertical-align:bottom"></td>
    <td style="text-align:right">
      <asp:Button ID="btnAddNewMaster" runat="server" Text="Add New" OnClick="btnAddNewMaster_Click" cssclass="cssButton" />        
    </td>
    <td style="width:10px;"> &nbsp;</td>
     <td style="text-align:right" >
      <asp:Button ID="btnClose" runat="server" Text="Close" OnClick="btnClose_Click" cssclass="cssButton" />        
    </td>
    <td style="width:100px; text-align:center">      
    </td>
  </tr>
  </table>
    
  <%-- grid --%>
  <asp:UpdatePanel ID="udpMaster" runat="server">
  <ContentTemplate> 
      
    <UserDefined:CustomGridview id="gvwMaster" runat="server" 
                  DataSourceID="dtsMasterAccessRights" 
                  ShowHeaderWhenEmpty = "true"
                  CellPadding="4"  
                  PagerSettings-Position="Top"                   
                  GridLines="Both" 
                  AllowPaging="True" 
                  PageSize="10"
                  DataKeyNames="AccessRight_ID" 
                  AllowSorting="true"
                  EmptyDataText="There is no record found"                                           
                  AutoGenerateColumns="false"                                                                                 
                  CssClass="table table-bordered table-condensed table-hover" 
                  HeaderStyle-CssClass="cssGridViewHeader" 
                  RowStyle-CssClass="cssGridViewRow"
                  AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                  PagerStyle-CssClass="cssGridPager"
                  EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">            
      <columns>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="AccessRight_ID, System_Code" DataNavigateUrlFormatString="~/SharePointMasterAccessRightEntry.aspx?id={0}&t={1}" DataTextField="Group_Desc"        HeaderText="Group"  SortExpression="Group_Desc" HeaderStyle-HorizontalAlign="Left" VIsible="true"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="AccessRight_ID, System_Code" DataNavigateUrlFormatString="~/SharePointMasterAccessRightEntry.aspx?id={0}&t={1}" DataTextField="AccessRight_ID"        HeaderText="Code"          ControlStyle-Width="150px"  SortExpression="Code"        HeaderStyle-HorizontalAlign="Left" visible="false"/>               
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="AccessRight_ID, System_Code" DataNavigateUrlFormatString="~/SharePointMasterAccessRightEntry.aspx?id={0}&t={1}" DataTextField="AccessRight_Desc"        HeaderText="Description ▲"  SortExpression="Description" HeaderStyle-HorizontalAlign="Left"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="AccessRight_ID, System_Code" DataNavigateUrlFormatString="~/SharePointMasterAccessRightEntry.aspx?id={0}&t={1}" DataTextField="Status_Desc" HeaderText="Status"        ControlStyle-Width="150px"  SortExpression="Status_Desc" HeaderStyle-HorizontalAlign="Left"/>
        
      </columns>  
    </UserDefined:CustomGridview>
        
  </ContentTemplate>
  <Triggers>
    <asp:AsyncPostBackTrigger ControlID="btnSearchMaster" EventName="Click" />
  </Triggers>
  </asp:UpdatePanel>              

  <%-- animation --%>
  <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="udpMaster">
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


