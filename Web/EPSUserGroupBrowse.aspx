<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="EPSUserGroupBrowse.aspx.vb" Inherits="EPSUserGroupBrowse" ValidateRequest="false" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select master --%>
  <asp:ObjectDataSource ID="dtsMasters" runat="server" TypeName="EPSManager" DataObjectTypeName="UserGroup" SelectMethod="GetMasterUserGroups" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode"       QueryStringField="t"   Type="String" />
      <asp:ControlParameter ControlID="txtSearchCode"        Name="rStrCode"        Type="String" />
      <asp:ControlParameter ControlID="txtSearchDescription" Name="rStrDescription" Type="String" />
      <asp:ControlParameter ControlID="lstSearchStatus"      Name="rStrStatus"      Type="String" PropertyName="SelectedValue" />
      <asp:Parameter                                         Name="rObjMessage"     Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsMasterListStatus" runat="server" SelectMethod="GetMasterList" TypeName="EPSManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"   Type="String" />
      <asp:Parameter Name="rStrSourceTable" DefaultValue="SYS_UserHeadStatus" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <asp:HiddenField ID="txtSourceTable" runat="server" />
  <asp:Label ID="lblPageTitle" runat="server" Text="Detail" CssClass="cssScreenTitle"/><br />
  <asp:Label ID="lblSystemCompanyName" runat="server" Text="Text" /><br /><br />
  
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
          <asp:TextBox ID="txtSearchCode" runat="server" class="cssTextBox" Width="300px" MaxLength="0" />
          <%--<asp:RegularExpressionValidator runat="server" ID="revCode" ControlToValidate="txtSearchCode" ErrorMessage="Please enter the following valid range of characters: a to z, A to Z, 0 to 9, -, _" Display="None"/>--%>
          <%--<ajaxToolkit:ValidatorCalloutExtender ID="vceCode2" runat="Server" TargetControlID="revCode" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />--%>
        </td>
        <td style="width:30px"></td>
        <td style="width:150px"></td>
        <td style="width:350px"></td>
        <td style="width:10px"></td>
        <td></td>
      </tr>
      <tr>
        <td style="width:100px"><asp:Label ID="lblDescription" runat="server" Text="Description"/></td>
        <td><asp:TextBox ID="txtSearchDescription" runat="server" class="cssTextBox" Width="300px" MaxLength="0" /></td>
        <td></td>
        <td><asp:Label ID="lblStatus" runat="server" Text="Status"/></td>
        <td><asp:DropDownList ID="lstSearchStatus" runat="server" DataSourceID="dtsMasterListStatus" DataTextField="Description" DataValueField="Code" Width="304px" class="cssDropdown" /></td>
        <td></td>
        <td><asp:Button ID="btnSearchMaster" runat="server" Text="Search"  OnClick="btnSearchMaster_Click" class="cssButton" /></td>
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
      <asp:Button ID="btnAddNewMaster" runat="server" Text="Add New" OnClick="btnAddNewMaster_Click" class="cssButton" />        
    </td>
    <td style="width:10px;"> &nbsp;</td>
     <td style="text-align:right" >
      <asp:Button ID="btnClose" runat="server" Text="Close" OnClick="btnClose_Click" class="cssButton" />        
    </td>
    <td style="width:100px; text-align:center">      
    </td>
  </tr>
  </table>
    
  <%-- grid --%>
  <asp:UpdatePanel ID="udpMaster" runat="server">
  <ContentTemplate> 
      
    <UserDefined:CustomGridview id="gvwMaster" runat="server" 
                  DataSourceID="dtsMasters" 
                  ShowHeaderWhenEmpty = "true"
                  CellPadding="4"  
                  PagerSettings-Position="Top"                   
                  GridLines="Both" 
                  AllowPaging="True" 
                  PageSize="10"
                  DataKeyNames="Code" 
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
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Code, System_Code" DataNavigateUrlFormatString="~/EPSUserGroupEntry.aspx?id={0}&t={1}" DataTextField="Code"        HeaderText="Code"          ControlStyle-Width="250px"  SortExpression="Code"        HeaderStyle-HorizontalAlign="Left"/>               
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Code, System_Code" DataNavigateUrlFormatString="~/EPSUserGroupEntry.aspx?id={0}&t={1}" DataTextField="Description" HeaderText="Description ▲" ControlStyle-Width="550px"  SortExpression="Description" HeaderStyle-HorizontalAlign="Left"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Code, System_Code" DataNavigateUrlFormatString="~/EPSUserGroupEntry.aspx?id={0}&t={1}" DataTextField="Status_Desc" HeaderText="Status"        ControlStyle-Width="150px"  SortExpression="Status_Desc" HeaderStyle-HorizontalAlign="Left"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Code, System_Code" DataNavigateUrlFormatString="~/EPSUserGroupEntry.aspx?id={0}&t={1}" DataTextField="Sequence"    HeaderText="Seq"           ControlStyle-Width="120px"  SortExpression="Sequence"    HeaderStyle-HorizontalAlign="Left"/>
      </Columns>  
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

