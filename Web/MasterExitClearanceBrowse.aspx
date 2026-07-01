<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="MasterExitClearanceBrowse.aspx.vb" Inherits="MasterExitClearanceBrowse"  ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select master --%>
  <asp:ObjectDataSource ID="dtsMasters" runat="server" TypeName="ExitClearanceDetailManager" DataObjectTypeName="ExitClearanceDetail" SelectMethod="GetMasterExitClearances" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:ControlParameter ControlID="txtSearchCode"        Name="rStrCode"        Type="String" />
      <asp:ControlParameter ControlID="txtSearchDescription" Name="rStrDescription" Type="String" />
      <asp:ControlParameter ControlID="lstSearchHandler"     Name="rStrHandler"     Type="String" PropertyName="SelectedValue" />
      <asp:ControlParameter ControlID="lstSearchStatus"      Name="rStrStatus"      Type="String" PropertyName="SelectedValue" />
      <asp:ControlParameter ControlID="txtUserID"            Name="rStrUserID"      Type="String" /> 
      <asp:Parameter                                         Name="rObjMessage"     Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsMasterListStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSMASTERSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
    <asp:ObjectDataSource ID="dtsMasterListHandler" runat="server" SelectMethod="GetUserHandlerList" TypeName="ExitClearanceDetailManager">
    <SelectParameters>
      <asp:ControlParameter ControlID="txtUserID" Name="rStrUserID" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

     <%-- buttons --%>
 <div class="buttons"> 
        <asp:Label ID="lblPageTitle" runat="server" Text="Browse" CssClass="cssScreenTitle"/>
        <asp:Button ID="btnAddNewMaster" runat="server" Text="Add New" OnClick="btnAddNewMaster_Click" class="cssButton" />
 </div>
     
    <br><br>
  <asp:HiddenField ID="txtUserID" runat="server" />
  
  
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
        <td style="width:150px"><asp:Label ID="lblCode" runat="server" Text="Code"/></td>
        <td style="width:350px"><asp:TextBox ID="txtSearchCode" runat="server" class="cssTextBox" Width="300px" MaxLength="6" /></td>
        <td style="width:30px"></td>
        <td style="width:150px"><asp:Label ID="lblDescription" runat="server" Text="Description"/></td>
        <td style="width:350px"><asp:TextBox ID="txtSearchDescription" runat="server" class="cssTextBox" Width="300px" MaxLength="255" /></td>
        <td style="width:10px">&nbsp;</td>
        <td></td>
        <td style="width:30px">&nbsp;</td>
      </tr>
      <tr>
        <td><asp:Label ID="lblHandler" runat="server" Text="Handler"/></td>
        <td><asp:DropDownList ID="lstSearchHandler" runat="server" DataSourceID="dtsMasterListHandler" DataTextField="Description" DataValueField="Code" Width="304px" class="cssDropdown" /></td>
        <td></td>
        <td><asp:Label ID="lblStatus" runat="server" Text="Status"/></td>
        <td><asp:DropDownList ID="lstSearchStatus" runat="server" DataSourceID="dtsMasterListStatus" DataTextField="Description" DataValueField="Code" Width="304px" class="cssDropdown" /></td>
        <td></td>
        <td><asp:Button ID="btnSearchMaster" runat="server" Text="Search"  OnClick="btnSearchMaster_Click" class="cssButton" /></td>
        <td></td>
      </tr>      
      </table>    
    </div>
  </asp:Panel>
  
  <br />
 
    
  <%-- grid --%>
  <asp:UpdatePanel ID="udpMaster" runat="server" >
  <ContentTemplate> 
     
    <UserDefined:CustomGridview id="gvwMaster" runat="server" 
                  DataSourceID="dtsMasters" 
                  CellPadding="4"  
                  PagerSettings-Position="Top"                   
                  GridLines="Both" 
                  AllowPaging="True" 
                  PageSize="10"
                  DataKeyNames="ExitClearanceCheckList_Code" 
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
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="ExitClearanceCheckList_Code" DataNavigateUrlFormatString="~/MasterExitClearanceEntry.aspx?id={0}" DataTextField="ExitClearanceCheckList_Code"        HeaderText="Code"          ControlStyle-Width="100px" SortExpression="Code"                               HeaderStyle-HorizontalAlign="Left"/>               
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="ExitClearanceCheckList_Code" DataNavigateUrlFormatString="~/MasterExitClearanceEntry.aspx?id={0}" DataTextField="ExitClearanceCheckList_Desc"        HeaderText="Description ▲" ControlStyle-Width="400px" SortExpression="Description"                        HeaderStyle-HorizontalAlign="Left"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="ExitClearanceCheckList_Code" DataNavigateUrlFormatString="~/MasterExitClearanceEntry.aspx?id={0}" DataTextField="ExitClearanceCheckList_HandlerDesc" HeaderText="Handler"       ControlStyle-Width="140px" SortExpression="ExitClearanceCheckList_HandlerDesc" HeaderStyle-HorizontalAlign="Left"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="ExitClearanceCheckList_Code" DataNavigateUrlFormatString="~/MasterExitClearanceEntry.aspx?id={0}" DataTextField="Status_Desc"                        HeaderText="Status"        ControlStyle-Width="100px" SortExpression="Status_Desc"                        HeaderStyle-HorizontalAlign="Left"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="ExitClearanceCheckList_Code" DataNavigateUrlFormatString="~/MasterExitClearanceEntry.aspx?id={0}" DataTextField="Sequence"                           HeaderText="Seq"           ControlStyle-Width="80px"  SortExpression="Sequence"                           HeaderStyle-HorizontalAlign="Left"/>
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

