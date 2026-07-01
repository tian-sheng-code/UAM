<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="MasterBankTokenEntityGroupBrowse.aspx.vb" Inherits="MasterBankTokenEntityGroupBrowse" ValidateRequest="false" %>

<asp:Content ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager runat="server" />

  <%-- grid --%>
  <asp:ObjectDataSource ID="dtsList" runat="server" TypeName="MasterBankTokenEntityGroupManager" 
    DataObjectTypeName="MasterBankTokenEntityGroup" SelectMethod="GetMasterBankTokenEntityGroupList" 
    SortParameterName="rStrSort" OnSelected="dtsList_Selected">
    <SelectParameters>
      <asp:Parameter        DefaultValue =""                        Name="rStrGroupCode"        Type="String" />
      <asp:ControlParameter ControlID="txtSearchGroupDescription"   Name="rStrGroupDescription" Type="String" />
      <asp:ControlParameter ControlID="lstSearchBank"               Name="rStrBankCode"         Type="String" PropertyName="SelectedValue" />
      <asp:ControlParameter ControlID="lstSearchLocation"           Name="rStrLocationCode"     Type="String" PropertyName="SelectedValue" />
      <asp:ControlParameter ControlID="lstSearchOrgStruct"          Name="rStrOrgStructCode"    Type="String" PropertyName="SelectedValue" />
      <asp:ControlParameter ControlID="lstSearchStatus"             Name="rStrStatus"           Type="String" PropertyName="SelectedValue" />
      <asp:Parameter                                                Name="rObjMessage"          Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsMasterListStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSMASTERSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsBank" runat="server" SelectMethod="GetMasterListActive" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="MASTERBANKTOKENBANK" Type="String" />
      <asp:Parameter Name="rStrCultureCode" DefaultValue='<%= GeneralManager.GetUserCulture() %>' Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsLocation" runat="server" SelectMethod="GetMasterListActive" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="MASTERBANKTOKENLOCATION" Type="String" />
      <asp:Parameter Name="rStrCultureCode" DefaultValue='<%= GeneralManager.GetUserCulture() %>' Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

 <asp:ObjectDataSource ID="dtsOrgStruct" runat="server" SelectMethod="GetOrgStructList" TypeName="OrgStructManager">
  </asp:ObjectDataSource>

  <asp:HiddenField ID="txtSourceTable" runat="server" Value="MASTERBANKTOKENENTITYGROUP" />

        <div class="col-12" style="margin-bottom: 25px;">
        <div class="title2">
            <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
        </div>
    </div>

    <div class="buttons" style="margin-bottom: 7px;">

        <div class="btn-group-customize btn-group">

                    <asp:Button ID="btnAddNew" runat="server" Text="Add New" OnClick="btnAddNew_Click" class="cssButton" />   
        </div>

    </div>

    <div class="accordion">
        <div class="card">
            <div class="card-header" id="headingOne">
                <h5 class="mb-0">
                    <button class="btn btn-card-header" type="button" data-toggle="collapse" data-target="#collapseOne" aria-expanded="true" aria-controls="collapseOne">
                        <asp:Label runat="server" ID="lblSearchPanel" Text="Search Panel" Font-Bold="true" />

                    </button>

                </h5>
                <div class="btn_search_panel_wrap">
                    <asp:Button ID="btnSearch" runat="server" Text="Search"  OnClick="btnSearch_Click" Style="display: inline-block;" class="btn btn-accordion" CausesValidation="false" />
                    <asp:Image ID="imgSpinner" CssClass="img_Spinner" runat="server" ImageUrl="~/Images/spinner.gif" Style="display: none" />
                </div>

            </div>

            <div id="collapseOne" class="collapse show" aria-labelledby="headingOne" data-parent="#accordionExample">
                <div class="card-body">

                    <table>
      <tr>
        <td style="width:100px"><asp:Label ID="lblGroupDescription" runat="server" Text="Group Description"/></td>
        <td><asp:TextBox ID="txtSearchGroupDescription" runat="server" class="cssTextBox" Width="300px" MaxLength="50" /></td>
        <td style="width:30px"></td>
        <td style="width:150px"><asp:Label ID="lblBank" runat="server" Text="Bank"/></td>
        <td style="width:350px"><asp:DropDownList ID="lstSearchBank" runat="server" DataSourceID="dtsBank" DataTextField="Description" DataValueField="Code" Width="304px" class="cssDropdown" OnDataBound="lst_DataBound" /></td>
        <td style="width:10px">&nbsp;</td>
        <td></td>
        <td style="width:30px">&nbsp;</td>
      </tr>
      <tr>
        <td style="width:100px">  <asp:Label ID="lblCompany" runat="server" Text="Entity" /> </td>
        <td><asp:DropDownList ID="lstSearchOrgStruct" runat="server" DataSourceID="dtsOrgStruct" DataTextField="OrgStruct_Description" DataValueField="OrgStruct_Code" Width="304px" class="cssDropdown" OnDataBound="lst_DataBound" /></td>
        <td style="width:30px"></td>
        <td style="width:100px"><asp:Label ID="lblLocation" runat="server" Text="Location"/></td>
        <td><asp:DropDownList ID="lstSearchLocation" runat="server" DataSourceID="dtsLocation" DataTextField="Description" DataValueField="Code" Width="304px" class="cssDropdown" OnDataBound="lst_DataBound" /></td>
        <td style="width:10px"></td>
        <td></td>
        <td></td>
      </tr>      
        <tr>
          <td style="width:100px"><asp:Label ID="lblStatus" runat="server" Text="Status"/> </td>
          <td><asp:DropDownList ID="lstSearchStatus" runat="server" DataSourceID="dtsMasterListStatus" DataTextField="Description" DataValueField="Code" Width="304px" class="cssDropdown" OnDataBound="lst_DataBound" /></td>
          <td style="width:30px">&nbsp;</td>
          <td style="width:100px"></td>
          <td></td>
          <td style="width:10px">&nbsp;</td>
          <td></td>
          <td>&nbsp;</td>
        </tr>
      </table>


                </div>
            </div>
        </div>
    </div>


  <%-- animation --%>
  <asp:Panel  ID="pnlSearch" runat="server" CssClass="cssSearchPanel" BorderWidth="1" style="display:none;">

  </asp:Panel>
    <ajaxToolkit:CollapsiblePanelExtender ID="cpe" runat="Server"
    TargetControlID="pnlSearch"
    CollapsedSize="0"
    ExpandedSize="0"
    Collapsed="false" ScrollContents="false" 
    ExpandControlID="lblSearchPanel"
    CollapseControlID="lblSearchPanel"
    TextLabelID="lblSearchPanel"
    CollapsedText="Search Panel [+]"
    ExpandedText="Search Panel [-]" 
    ExpandDirection="Vertical" />  
  <br /> 
    
  <%-- grid --%>
  <asp:UpdatePanel ID="udpMaster" runat="server" >
  <ContentTemplate> 
     
    <UserDefined:CustomGridview id="gvwList" runat="server" 
                  DataSourceID="dtsList"       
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
                  EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                  OnSorting="gvwList_Sort"
      Width="100%"
      >            
      <Columns> 
            <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Code" DataNavigateUrlFormatString="~/MasterBankTokenEntityGroupEntry.aspx?id={0}" DataTextField="Description"     HeaderText="Company Group" SortExpression="Description"    HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign ="Left" ControlStyle-Width ="150px" /> 
            <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Code" DataNavigateUrlFormatString="~/MasterBankTokenEntityGroupEntry.aspx?id={0}" DataTextField="OrgStruct_Desc"  HeaderText="Company ▲"     SortExpression="OrgStruct_Desc" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign ="Left" />
            <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Code" DataNavigateUrlFormatString="~/MasterBankTokenEntityGroupEntry.aspx?id={0}" DataTextField="Bank_Desc"       HeaderText="Bank ▲"        SortExpression="Bank_Desc"      HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign ="Left" ControlStyle-Width ="150px"/>
            <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Code" DataNavigateUrlFormatString="~/MasterBankTokenEntityGroupEntry.aspx?id={0}" DataTextField="Location_Desc"   HeaderText="Location ▲"    SortExpression="Location_Desc"  HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign ="Left" ControlStyle-Width ="200px"/>
            <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Code" DataNavigateUrlFormatString="~/MasterBankTokenEntityGroupEntry.aspx?id={0}" DataTextField="Status_Desc"     HeaderText="Status"        SortExpression="Status_Desc"    HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign ="Left" ControlStyle-Width ="80px"/>
      </Columns>  
    </UserDefined:CustomGridview>
 
  </ContentTemplate>
  <Triggers>
    <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
  </Triggers>
  </asp:UpdatePanel>              

  <%-- animation --%>
  <ajaxToolkit:UpdatePanelAnimationExtender runat="server" TargetControlID="udpMaster">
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