<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="SystemDeactivateBrowse.aspx.vb" Inherits="SystemDeactivateBrowse" ValidateRequest="false" %>

<asp:Content ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager runat="server" />

  <%-- select user --%>
  <asp:ObjectDataSource ID="dtslist" runat="server" TypeName="SystemDeactivateManager" DataObjectTypeName="SystemDeactivate" SelectMethod="GetSystemDeactivates" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:ControlParameter ControlID="txtSearchSystemCode"         Name="rStrSystemCode"         Type="String" />
      <asp:ControlParameter ControlID="txtSearchSystemDescription"  Name="rStrSystemDescription"  Type="String" />
      <asp:ControlParameter ControlID="txtSearchSystemTemplate"     Name="rStrSystemTemplate"     Type="String" />
      <asp:ControlParameter ControlID="lstSearchStatus"             Name="rStrStatus"             Type="String" PropertyName="SelectedValue" />
      <asp:Parameter                                                Name="rObjMessage"            Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:Parameter Name="rStrSourceTable" DefaultValue="SYSMASTERSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

<%-- buttons --%>
<div class="buttons"> 
          <asp:Label ID="lblPageTitle" runat="server" Text="System for Deactivation Setup" CssClass="cssScreenTitle"/> 
          <asp:Button ID="btnAddNew" runat="server" Text="Add New" OnClick="btnAddNew_Click" class="cssButton" />   
</div>
<br /><br />


  <%-- search --%>
  <asp:Panel ID="pnlSearch"  runat="server" CssClass="cssSearchPanel" BorderWidth="1">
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
        <td style="width:150px"><asp:Label ID="lblSystemCode" runat="server" Text="System Code"/></td>
        <td style="width:350px"><asp:TextBox ID="txtSearchSystemCode" runat="server" class="cssTextBox" Width="300px" MaxLength="12" /></td>
        <td style="width:30px"></td>
        <td style="width:150px"><asp:Label ID="lblSystemTemplate" runat="server" Text="System Template"/></td>
        <td style="width:350px"><asp:TextBox ID="txtSearchSystemTemplate" runat="server" class="cssTextBox" Width="300px" MaxLength="20" /></td>
        <td></td>
        <td></td>
        <td style="width:30px"> &nbsp;</td>
      </tr>
      <tr>
        <td><asp:Label ID="lblSystemDescription" runat="server" Text="System Description"/></td>
        <td><asp:TextBox ID="txtSearchSystemDescription" runat="server" class="cssTextBox" Width="300px" MaxLength="100" /></td>
        <td></td>
        <td><asp:Label ID="lblStatus" runat="server" Text="Status"/></td>
        <td><asp:DropDownList ID="lstSearchStatus" runat="server" DataSourceID="dtsStatus" DataTextField="Description" DataValueField="Code" Width="300px" class="cssDropdown" /></td>
        <td></td>
        <td><asp:Button ID="btnSearch" runat="server" Text="Search"  OnClick="btnSearch_Click" class="cssButton" /></td>
        <td></td>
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
  <asp:UpdatePanel ID="udpGrid" runat="server">
  <ContentTemplate> 
      
    <UserDefined:CustomGridview id="gvwList" runat="server" 
                  DataSourceID="dtsList" 
                  CellPadding="4"  
                  PagerSettings-Position="Top"                   
                  GridLines="Both" 
                  AllowPaging="True" 
                  PageSize="10"
                  DataKeyNames="System_Code" 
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
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="System_Code" DataNavigateUrlFormatString="~/SystemDeactivateEntry.aspx?id={0}" DataTextField="System_Code"          HeaderText="System Code"      ControlStyle-Width="150px"  SortExpression="System_Description"   HeaderStyle-HorizontalAlign="Left"/>               
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="System_Code" DataNavigateUrlFormatString="~/SystemDeactivateEntry.aspx?id={0}" DataTextField="System_Description"   HeaderText="System Name ▲"    ControlStyle-Width="300px"  SortExpression="System_Description"   HeaderStyle-HorizontalAlign="Left"/>               
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="System_Code" DataNavigateUrlFormatString="~/SystemDeactivateEntry.aspx?id={0}" DataTextField="System_Template"      HeaderText="System Template"  ControlStyle-Width="150px"  SortExpression="System_Template"      HeaderStyle-HorizontalAlign="Left"/>               
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="System_Code" DataNavigateUrlFormatString="~/SystemDeactivateEntry.aspx?id={0}" DataTextField="Status_Desc"          HeaderText="Status"           ControlStyle-Width="150px"  SortExpression="Status_Desc"          HeaderStyle-HorizontalAlign="Left"/>
      </Columns>  
    </UserDefined:CustomGridview>
        
  </ContentTemplate>
  <Triggers>
    <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
  </Triggers>
  </asp:UpdatePanel>              

  <%-- animation --%>
  <ajaxToolkit:UpdatePanelAnimationExtender runat="server" TargetControlID="udpGrid">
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