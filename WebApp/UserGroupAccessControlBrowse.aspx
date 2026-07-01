<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeFile="UserGroupAccessControlBrowse.aspx.vb" Inherits="UserGroupAccessControlBrowse" ValidateRequest="false" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select master --%>
  <asp:ObjectDataSource ID="dtsMasters" runat="server" TypeName="MasterManager" DataObjectTypeName="Master" SelectMethod="GetMasters" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:ControlParameter ControlID="txtSearchCode"        Name="rStrCode"        Type="String" />
      <asp:ControlParameter ControlID="txtSearchDescription" Name="rStrDescription" Type="String" />
      <asp:ControlParameter ControlID="lstSearchStatus"      Name="rStrStatus"      Type="String" PropertyName="SelectedValue" />
      <asp:ControlParameter ControlID="txtSourceTable"       Name="rStrSourceTable" Type="String" DefaultValue="MASTERUSERGROUP"  />
      <asp:Parameter                                         Name="rObjMessage"     Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsMasterListStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSMASTERSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

<%-- buttons --%>
<div class="buttons">  
        <asp:HiddenField ID="txtSourceTable" runat="server" />
        <asp:Label ID="lblPageTitle" runat="server" Text="Browse" CssClass="cssScreenTitle"/> 
        <asp:Button ID="btnAddNewMaster" runat="server" Text="Add New" OnClick="btnAddNewMaster_Click" class="cssButton" /> 
</div>
<br /><br />

  <%-- search --%>
  <asp:Panel  ID="pnlSearch"  runat="server" CssClass="cssSearchPanel" BorderWidth="1">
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
        <td style="width:150px"><asp:Label ID="lblCode" runat="server" Text="Code"/></td>
        <td style="width:250px">
          <asp:TextBox ID="txtSearchCode" runat="server" class="cssTextBox" Width="250px" MaxLength="0" />
          <%--<asp:RegularExpressionValidator runat="server" ID="revCode" ControlToValidate="txtSearchCode" ErrorMessage="Please enter the following valid range of characters: a to z, A to Z, 0 to 9, -, _" Display="None"/>--%>
          <%--<ajaxToolkit:ValidatorCalloutExtender ID="vceCode2" runat="Server" TargetControlID="revCode" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />--%>
        </td>
        <td style="width:30px"></td>
        <td style="width:150px"></td>
        <td style="width:250px"></td>
        <td style="width:10px"></td>
        <td></td>
      </tr>
      <tr>
        <td style="width:100px"><asp:Label ID="lblDescription" runat="server" Text="Description"/></td>
        <td><asp:TextBox ID="txtSearchDescription" runat="server" class="cssTextBox" Width="250px" MaxLength="0" /></td>
        <td></td>
        <td><asp:Label ID="lblStatus" runat="server" Text="Status"/></td>
        <td><asp:DropDownList ID="lstSearchStatus" runat="server" DataSourceID="dtsMasterListStatus" DataTextField="Description" DataValueField="Code" Width="250px" class="cssDropdown" /></td>
        <td></td>
        <td><asp:Button ID="btnSearchMaster" runat="server" Text="Search"  OnClick="btnSearchMaster_Click" class="cssButton" /></td>
      </tr>      
      </table>    
    </div>
  </asp:Panel>
    <ajaxToolkit:CollapsiblePanelExtender ID="cpe" runat="Server"
    TargetControlID="pnlSearch"
    CollapsedSize="40"
    ExpandedSize="150"
    Collapsed="false" ScrollContents="false" 
    ExpandControlID="lblSearchPanel"
    CollapseControlID="lblSearchPanel"
    TextLabelID="lblSearchPanel"
    CollapsedText="Search Panel [+]"
    ExpandedText="Search Panel [-]" 
    ExpandDirection="Vertical" />
  <br />
  
 
             
     
    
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
                  CssClass="cssGridView" 
                  HeaderStyle-CssClass="cssGridViewHeader" 
                  RowStyle-CssClass="cssGridViewRow"
                  AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                  PagerStyle-CssClass="cssGridPager"
                  EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">            
      <Columns>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Code, Source_Table" DataNavigateUrlFormatString="~/UserGroupAccessControlEntry.aspx?id={0}&t={1}" DataTextField="Code"        HeaderText="Code"          ControlStyle-Width="150px" SortExpression="Code"        HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign ="Left" />               
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Code, Source_Table" DataNavigateUrlFormatString="~/UserGroupAccessControlEntry.aspx?id={0}&t={1}" DataTextField="Description" HeaderText="Description ▲" ControlStyle-Width="400px" SortExpression="Description" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign ="Left" />
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Code, Source_Table" DataNavigateUrlFormatString="~/UserGroupAccessControlEntry.aspx?id={0}&t={1}" DataTextField="Status_Desc" HeaderText="Status"        ControlStyle-Width="150px" SortExpression="Status_Desc" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign ="Left" />
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Code, Source_Table" DataNavigateUrlFormatString="~/UserGroupAccessControlEntry.aspx?id={0}&t={1}" DataTextField="Sequence"    HeaderText="Seq"           ControlStyle-Width="50px"  SortExpression="Sequence"    HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign ="Left" />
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

