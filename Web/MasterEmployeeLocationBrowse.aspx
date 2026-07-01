<%@ Page Title="" Language="VB" MasterPageFile="~/CommonMasterPage.master" ValidateRequest="false" AutoEventWireup="false" CodeBehind="MasterEmployeeLocationBrowse.aspx.vb" Inherits="MasterEmployeeLocationBrowse" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>
<asp:Content ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager runat="server" />

  <%-- select master Item Category --%>
  <asp:ObjectDataSource ID="dtsMasterEmployeeLocation" runat="server" TypeName="EmployeeLocationManager" SelectMethod="GetEmployeeLocations" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:QueryStringParameter     Name="rStrLocationID"  DefaultValue=""  Type="String"    />
      <asp:ControlParameter ControlID="txtSearchDescription" Name="rStrDescription" Type="String" />
      <asp:ControlParameter ControlID="txtSearchShortDescription"        Name="rStrShortDescription"        Type="String" />
      <asp:ControlParameter ControlID="lstLocationType"    Name="rStrLocationType"    Type="String" />
      <asp:ControlParameter ControlID="lstParentLocation"        Name="rStrParentLocation_Description"        Type="String"  />
      <asp:ControlParameter ControlID="lstSearchStatus"      Name="rStrIsActive"      Type="String"  />      
      
      <asp:Parameter                                         Name="rObjMessage"     Type="Object" Direction="ReturnValue" />
      
    
    </SelectParameters>
  </asp:ObjectDataSource>

  <%-- select Status --%>
  <asp:ObjectDataSource ID="dtsMasterListStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSYESNO" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
  <%-- select Location Type --%>
  <asp:ObjectDataSource ID="dtsLocationType" runat="server" SelectMethod="GetLocationTypeList" TypeName="EmployeeLocationManager">
    <SelectParameters>
   
    </SelectParameters>    
  </asp:ObjectDataSource>

    <%-- select Location Type --%>
  <asp:ObjectDataSource ID="dtsParentLocation" runat="server" SelectMethod="GetParentLocationList" TypeName="EmployeeLocationManager">
    <SelectParameters>
   
    </SelectParameters>    
  </asp:ObjectDataSource>

 <%-- buttons --%>
     <div class="buttons">

     <asp:Label ID="lblPageTitle" runat="server" Text="Item Category Browse" CssClass="cssScreenTitle"/>
     
     </div>      
        
         <br /><br />

  <asp:HiddenField ID="txtUserID" runat="server" />
  <%-- search --%>
  <asp:Panel  ID="pnlSearch" runat="server" CssClass="cssSearchPanel" BorderWidth="1">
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
        <td style="width:150px"><asp:Label ID="lblDescription" runat="server" Text="Description"/></td>
        <td style="width:350px"><asp:TextBox ID="txtSearchDescription" runat="server" class="cssTextBox" Width="350px" MaxLength="0" /></td>
        <td style="width:30px"></td>
        
        <td style="width:150px"><asp:Label ID="lblShortDescription" runat="server" Text="Short Description"/></td>
        <td style="width:350px"><asp:TextBox ID="txtSearchShortDescription" runat="server" class="cssTextBox" Width="350px" MaxLength="0" /></td>
        
        <td style="width:30px"></td>
        <td style="width:10px"></td>
        <td></td>
      </tr>      
      
      <tr> 
        <td><asp:Label ID="lblLocationType" runat="server" Text="Location Type"/></td>
        <td><asp:DropDownList ID="lstLocationType" runat="server" DataSourceID="dtsLocationType" DataTextField="Location_Type" DataValueField="Location_Type" Width="350px" class="cssDropdown" /></td>
        <td></td>
        <td><asp:Label ID="lblParentLocation" runat="server" Text="Parent Location"/></td>
        <td><asp:DropDownList ID="lstParentLocation" runat="server" DataSourceID="dtsParentLocation" DataTextField="Description" DataValueField="Description" Width="350px" class="cssDropdown" /></td>
        <td></td>
        <td></td>
        <td></td>
      </tr>
      
      <tr> 
      
    
        <td><asp:Label ID="lblStatus" runat="server" Text="Active"/></td>
        <td><asp:DropDownList ID="lstSearchStatus" runat="server" DataSourceID="dtsMasterListStatus" DataTextField="Description" DataValueField="Code" Width="350px" class="cssDropdown" /></td>
        <td></td>
          <td></td>
        <td></td>
        <td></td>
          <td><asp:Button ID="btnSearchMasterEmployeeLocation" runat="server" Text="Search"  OnClick="btnSearchMasterEmployeeLocation_Click" class="cssButton" /></td>
      
      </tr>
      
      </table>    
    </div>
  </asp:Panel>
    <ajaxToolkit:CollapsiblePanelExtender ID="cpe" runat="Server"
    TargetControlID="pnlSearch"
    CollapsedSize="40"
    ExpandedSize="220"
    Collapsed="false" ScrollContents="false" 
    ExpandControlID="lblSearchPanel"
    CollapseControlID="lblSearchPanel"
    TextLabelID="lblSearchPanel"
    CollapsedText="Search Panel [+]"
    ExpandedText="Search Panel [-]" 
    ExpandDirection="Vertical" />
  <br />
  
 
            
    
    
  <%-- grid --%>
  <asp:UpdatePanel ID="udpMasterEmployeeLocation" runat="server">
  <ContentTemplate> 
      
    <UserDefined:CustomGridview id="gvwMasterEmployeeLocation" runat="server" 
                  DataSourceID="dtsMasterEmployeeLocation" 
                  ShowHeaderWhenEmpty = "true"
                  CellPadding="4"  
                  PagerSettings-Position="Top"                   
                  GridLines="Both" 
                  AllowPaging="True" 
                  PageSize="10"
                  DataKeyNames="Location_ID" 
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
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Location_ID" DataNavigateUrlFormatString="" DataTextField="Description"     HeaderText="Description ▲"          ControlStyle-Width="250px"  SortExpression="Description"            HeaderStyle-HorizontalAlign="Left"/>               
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Location_ID" DataNavigateUrlFormatString="" DataTextField="Short_Description"     HeaderText="Short Description"     ControlStyle-Width="150px" SortExpression="Short_Description"     HeaderStyle-HorizontalAlign="Left"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Location_ID" DataNavigateUrlFormatString="" DataTextField="Location_Type"   HeaderText="Location Type" ControlStyle-Width="100px"  SortExpression="Location_Type" HeaderStyle-HorizontalAlign="Left"/>        
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Location_ID" DataNavigateUrlFormatString="" DataTextField="Parent_Description"   HeaderText="Parent Description" ControlStyle-Width="250px"  SortExpression="Parent_Description" HeaderStyle-HorizontalAlign="Left"/>        
        <asp:CheckBoxField  DataField="Is_Active"     HeaderText="Active"      SortExpression="Is_Active" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Center"  />
     
       </Columns>  
    </UserDefined:CustomGridview>
        
  </ContentTemplate>
  <Triggers>
    <asp:AsyncPostBackTrigger ControlID="btnSearchMasterEmployeeLocation" EventName="Click" />
  </Triggers>
  </asp:UpdatePanel>              

  <%-- animation --%>
  <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="udpMasterEmployeeLocation">
  <Animations>
    <OnUpdating>
      <Sequence><HideAction AnimationTarget="imgSpinner" visible="true" /><Parallel Duration="0.001"><FadeOut MinimumOpacity=".7" /></Parallel></Sequence>
    </OnUpdating>
    <OnUpdated>
      <Sequence><Parallel Duration="0.001"><FadeIn MinimumOpacity=".7" /></Parallel><HideAction AnimationTarget="imgSpinner" /></Sequence>
    </OnUpdated>
  </Animations>                
  </ajaxToolkit:UpdatePanelAnimationExtender>
  
</asp:Content>