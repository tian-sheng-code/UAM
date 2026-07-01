<%@ Page Language="VB" MasterPageFile="~/PopupMasterPage.master" AutoEventWireup="false" CodeFile="CorporateCardList.aspx.vb" Inherits="CorporateCardList" %> 

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- grid --%>
  <asp:ObjectDataSource ID="dtsList" runat="server" TypeName="ItemCorporateCardManager" DataObjectTypeName="ItemCorporateCard" SelectMethod="GetItemCorporateCardList" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:Parameter Name="rStrItemCode" Type="String" DefaultValue="" />
      <asp:ControlParameter ControlID="txtBank"     Name="rStrBank"     Type="String" />
      <asp:ControlParameter ControlID="txtCardNo"   Name="rStrCardNo"   Type="String" />
      <asp:ControlParameter ControlID="lstCompany"  Name="rStrCompany"  Type="String" PropertyName="SelectedValue" />
      <asp:Parameter                                  Name="rStrStatus"    Type="String"   />
      <asp:Parameter                                  Name="rObjMessage"    Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsItemStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSITEMCARPARKHEADSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
    
  <asp:ObjectDataSource ID="dtsOrgStruct" runat="server" SelectMethod="GetOrgStructList" TypeName="OrgStructManager">
  </asp:ObjectDataSource>

  <asp:Label ID="lblPageTitle" runat="server" Text="Browse" CssClass="cssScreenTitle"/><br><br>
    
  <%-- search --%>
 <asp:Panel ID="Panel1" runat="server" CssClass="cssSearchPanelNoWidth" BorderWidth="1">
    <div class="cssSearchPanelDiv"  width="100%" style="text-align:left">
      <table>
      <tr>
        <td><asp:Label runat="server" ID="lblSearchPanel" Text="Search Panel" Font-Bold="true"/></td>
        <td></td>
        <td><asp:Image ID="imgSpinner" runat="server" ImageUrl="~/Images/spinner.gif" style="display:none" /></td>
      </tr>
      </table>  
                   
      <table style="margin-top:10px">
      <tr>
        <td style="width:100px"><asp:Label ID="lblBank" runat="server" Text="Bank"/></td>
        <td style="width:200px"><asp:TextBox ID="txtBank" runat="server" CssClass="cssTextBox" Width="200px" MaxLength="50" /></td>
        <td style="width:10px"></td>
     
        <td style="width:100px">
          <asp:Label ID="lblCardNo" runat="server" Text="Card No" />
        </td>
        <td style="width:200px">
          <asp:TextBox ID="txtCardNo" runat="server" class="cssTextBox" MaxLength="20" Width="200px" />
        </td>
        <td style="width:10px"></td>
        <td></td>
        <td style="width:10px">&nbsp;</td>
      </tr>
       <tr> 
        <td style="width:100px"><asp:Label ID="lblCompany" runat="server" Text="Company"/></td>
        <td style="width:200px"><asp:DropDownList ID="lstCompany" runat="server" 
            class="cssDropDown" DataSourceID="dtsOrgStruct" DataTextField="Short_Name" 
            DataValueField="OrgStruct_Code" Width="200px" OnDataBound="lst_DataBound" /></td>
         <td style="width:10px"></td>
        <td style="width:100px"></td>
        <td style="width:150px"> 
        </td>
        <td></td>
        <td>
          <asp:Button ID="btnSearch" runat="server" class="cssButton" 
            OnClick="btnSearch_Click" Text="Search" />
         </td>
        <td></td>
      </tr>
      </table>    
    </div>
  </asp:Panel>
  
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
                  PageSize="10"
                  DataKeyNames="Item_Code" 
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
        <asp:HyperLinkField Target="_self" DataTextField="Item_Code"           HeaderText="Code ▲"           ControlStyle-Width="50px"  SortExpression="Item_Code"          HeaderStyle-HorizontalAlign="Center"/>               
        <asp:HyperLinkField Target="_self" DataTextField="OwnedCompany_Desc"   HeaderText="Company"          ControlStyle-Width="80px"  SortExpression="OwnedCompany_Desc"  HeaderStyle-HorizontalAlign="Center"/>
        <asp:HyperLinkField Target="_self" DataTextField="Bank"                HeaderText="Bank"             ControlStyle-Width="80px"  SortExpression="Bank"               HeaderStyle-HorizontalAlign="Center"/>
        <asp:HyperLinkField Target="_self" DataTextField="CardHolder_Name"     HeaderText="CardHolder_Name"  ControlStyle-Width="120px"  SortExpression="CardHolder_Name"    HeaderStyle-HorizontalAlign="Center"/>
        <asp:HyperLinkField Target="_self" DataTextField="Card_Type"           HeaderText="Card_Type"        ControlStyle-Width="100px"  SortExpression="Card_Type"          HeaderStyle-HorizontalAlign="Center"/>
        <asp:HyperLinkField Target="_self" DataTextField="Card_No_Masked"      HeaderText="Card No"          ControlStyle-Width="100px"  SortExpression="Card_No"            HeaderStyle-HorizontalAlign="Center"/>
        <asp:HyperLinkField Target="_self" DataTextField="Expiry_Date_Display" HeaderText="Expiry Date"      ControlStyle-Width="80px"  SortExpression="Expiry_Date"        HeaderStyle-HorizontalAlign="Center"/>
        <asp:TemplateField ItemStyle-Width="50px" >
        <ItemTemplate>
        <asp:HiddenField ID="txtSysNo" Value='<%# Eval("CorporateCard_SysNo") %>' runat="server" />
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