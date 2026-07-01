<%@ Page Language="VB" MasterPageFile="~/PopupMasterPage.master" AutoEventWireup="false" CodeFile="BankTokenGroupList.aspx.vb" Inherits="BankTokenGroupList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

 <%-- grid --%>
  <asp:ObjectDataSource ID="dtsList" runat="server" TypeName="MasterBankTokenEntityGroupManager" 
    DataObjectTypeName="MasterBankTokenEntityGroup" SelectMethod="GetMasterBankTokenEntityGroupList" 
    SortParameterName="rStrSort" OnSelected="dtsList_Selected">
    <SelectParameters>
      <asp:Parameter                               Name="rStrGroupCode"        Type="String" />
      <asp:ControlParameter ControlID="txtSearchGroupDescription"   Name="rStrGroupDescription" Type="String" />
      <asp:ControlParameter ControlID="lstSearchBank"               Name="rStrBankCode"         Type="String" PropertyName="SelectedValue" />
      <asp:ControlParameter ControlID="lstSearchLocation"           Name="rStrLocationCode"     Type="String" PropertyName="SelectedValue" />
      <asp:ControlParameter ControlID="lstSearchOrgStruct"          Name="rStrOrgStructCode"    Type="String" PropertyName="SelectedValue" />
      <asp:Parameter        DefaultValue ="A"                       Name="rStrStatus"           Type="String" />
      <asp:Parameter                                                Name="rObjMessage"          Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsMasterListStatus" runat="server" SelectMethod="GetMasterListActive" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSMASTERSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsBank" runat="server" SelectMethod="GetMasterListActive" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="MASTERBANKTOKENBANK" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsLocation" runat="server" SelectMethod="GetMasterListActive" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="MASTERBANKTOKENLOCATION" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

 <asp:ObjectDataSource ID="dtsOrgStruct" runat="server" SelectMethod="GetOrgStructList" TypeName="OrgStructManager">
  </asp:ObjectDataSource>

  <asp:HiddenField ID="txtSourceTable" runat="server" Value="MASTERBANKTOKENENTITYGROUP" /> 
 
  <asp:Label ID="lblPageTitle" runat="server" Text="Browse" CssClass="cssScreenTitle"/><br/><br/>
 
   <asp:Panel  ID="pnlSearch" runat="server" CssClass="cssSearchPanel" BorderWidth="1">
    <div class="cssSearchPanelDiv">
      <table class ="cssSearchPanelTitle">
      <tr>
        <td style="text-align:left"><asp:Label runat="server" ID="lblSearchPanel" Text="Search Panel" Font-Bold="true"/></td>
        <td></td>
        <td><asp:Image ID="imgSpinner" runat="server" ImageUrl="~/Images/spinner.gif" style="display:none" /></td>
      </tr>
      </table>               
      <table style="margin-top:10px">
      <tr>
        <td style="width:100px"><asp:Label ID="lblGroupDescription" runat="server" Text="Group Description"/></td>
        <td><asp:TextBox ID="txtSearchGroupDescription" runat="server" class="cssTextBox" Width="200px" MaxLength="50" /></td>
        <td style="width:10px"></td>
        <td style="width:150px"><asp:Label ID="lblBank" runat="server" Text="Bank"/></td>
        <td style="width:350px"><asp:DropDownList ID="lstSearchBank" runat="server" DataSourceID="dtsBank" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdown" OnDataBound="lst_DataBound" /></td>
        <td style="width:10px">&nbsp;</td>
        <td></td>
        <td style="width:30px">&nbsp;</td>
      </tr>
      <tr>
        <td style="width:100px">  <asp:Label ID="lblCompany" runat="server" Text="Entity" /> </td>
        <td><asp:DropDownList ID="lstSearchOrgStruct" runat="server" DataSourceID="dtsOrgStruct" DataTextField="OrgStruct_Description" DataValueField="OrgStruct_Code" Width="200px" class="cssDropdown" OnDataBound="lst_DataBound" /></td>
        <td style="width:10px"></td>
        <td style="width:100px"><asp:Label ID="lblLocation" runat="server" Text="Location"/></td>
        <td><asp:DropDownList ID="lstSearchLocation" runat="server" DataSourceID="dtsLocation" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdown" OnDataBound="lst_DataBound" /></td>
        <td style="width:10px">&nbsp;</td>
          <td><asp:Button ID="btnSearch" runat="server" Text="Search"  OnClick="btnSearch_Click" class="cssButton" /></td>
          <td>&nbsp;</td>
      </tr>      
         
      </table>    
    </div>
  </asp:Panel>
   <ajaxToolkit:CollapsiblePanelExtender ID="cpe" runat="Server"
    TargetControlID="pnlSearch"
    CollapsedSize="40"
    ExpandedSize="130"
    Collapsed="false" ScrollContents="false" 
    ExpandControlID="lblSearchPanel"
    CollapseControlID="lblSearchPanel"
    TextLabelID="lblSearchPanel"
    CollapsedText="Search Panel [+]"
    ExpandedText="Search Panel [-]" 
    ExpandDirection="Vertical" />  
  <br /> 
 
  
 
  <%-- grid --%>
  <asp:UpdatePanel ID="udpList" runat="server" >
  <ContentTemplate> 
     
   <UserDefined:CustomGridview id="gvwList" runat="server" 
                  DataSourceID="dtsList"       
                  CellPadding="4"  
                  PagerSettings-Position="Top"                   
                  GridLines="Both" 
                  AllowPaging="True" 
                  PageSize="5"
                  DataKeyNames="Code" 
                  AllowSorting="true"
                  EmptyDataText="There is no record found"                                           
                  AutoGenerateColumns="false"                                                                                 
                  CssClass="cssGridView" 
                  HeaderStyle-CssClass="cssGridViewHeader" 
                  RowStyle-CssClass="cssGridViewRow"
                  AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                  PagerStyle-CssClass="cssGridPager"
                  EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                  OnSorting="gvwList_Sort"
      >            
      <Columns> 
            <asp:HyperLinkField Target="_self"  DataTextField="Description"     HeaderText="Company Group"    SortExpression="Description" HeaderStyle-HorizontalAlign="Center"      ItemStyle-HorizontalAlign ="Center" /> 
            <asp:HyperLinkField Target="_self"  DataTextField="OrgStruct_Desc"  HeaderText="Company ▲"        SortExpression="OrgStruct_Desc" HeaderStyle-HorizontalAlign="Center"   ItemStyle-HorizontalAlign ="Center" /> 
            <asp:HyperLinkField Target="_self"  DataTextField="Bank_Desc"       HeaderText="Bank ▲"           SortExpression="Bank_Desc" HeaderStyle-HorizontalAlign="Center"        ItemStyle-HorizontalAlign ="Center" />
            <asp:HyperLinkField Target="_self"  DataTextField="Location_Desc"   HeaderText="Location ▲"       SortExpression="Location_Desc" HeaderStyle-HorizontalAlign="Center"    ItemStyle-HorizontalAlign ="Center" />
            

             <asp:TemplateField ItemStyle-Width="100px" >
                <ItemTemplate> 
                  <asp:Button ID="btnSelect" runat="server" Text="Select" class="cssButton" />
                </ItemTemplate>
              </asp:TemplateField>
      </Columns>  
    </UserDefined:CustomGridview>
 
  </ContentTemplate>
  <Triggers>
    <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
  </Triggers>
  </asp:UpdatePanel>              

  <%-- animation --%>
  <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="udpList">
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
