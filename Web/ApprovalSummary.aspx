<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="ApprovalSummary.aspx.vb" Inherits="ApprovalSummary" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" Runat="Server">

 <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select History --%>
  <asp:ObjectDataSource ID="dtsSummary" runat="server" TypeName="ApprovalManager" DataObjectTypeName="Approval" SelectMethod="GetApprovalsSummary" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:ControlParameter ControlID="txtSearchSystemName"  Name="rStrSystemDesc"  Type="String" />
      <asp:ControlParameter ControlID="txtSearchCompanyName"  Name="rStrSystemCompanyName"  Type="String" />
      <asp:Parameter                                     Name="rObjMessage" Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>

 
   <%-- buttons --%>
 <div class="buttons">

     <asp:Label ID="lblPageTitle" runat="server" Text="Browse" CssClass="cssScreenTitle"/> 
    
   </div>
 <br /><br />
  
  <%-- search --%>
      
  <asp:Panel ID="pnlSearch" runat="server" CssClass="cssSearchPanel" BorderWidth="1" >
    <div class="cssSearchPanelDiv" width="100%">
      <table class ="cssSearchPanelTitle">
      <tr>
        <td><asp:Label runat="server" ID="lblSearchPanel" Text="Search Panel" Font-Bold="true"/></td>
        <td></td>
        <td><asp:Image ID="imgSpinner" runat="server" ImageUrl="~/Images/spinner.gif" style="display:none" /></td>
      </tr>
      </table>               
      <table style="margin-top:10px" width="100%">
        <tr>
          <td style="width:150px"><asp:Label ID="lblSearchSystemName" runat="server" Text="System Name"/></td>
          <td style="width:300px"><asp:TextBox ID="txtSearchSystemName" runat="server" class="cssTextBox" Width="300px" MaxLength="80" /></td>
          <td style="width:30px">&nbsp;</td>
          <td style="width:150px"><asp:Label ID="lblSearchCompanyName" runat="server" Text="Company Name"/></td>
          <td style="width:350px"><asp:TextBox ID="txtSearchCompanyName" runat="server" class="cssTextBox" Width="300px" MaxLength="80" /></td>
          <td style="width:30px">&nbsp;</td>
          <td><asp:Button ID="btnSearch" runat="server" Text="Search"  OnClick="btnSearch_Click" class="cssButton" /></td>
          <td style="width:10px"> </td>
        </tr>
      </table>    
    </div>
  </asp:Panel>
 <ajaxToolkit:CollapsiblePanelExtender ID="cpe" runat="Server"
    TargetControlID="pnlSearch"
    CollapsedSize="40"
    ExpandedSize="110"
    Collapsed="false" ScrollContents="false" 
    ExpandControlID="lblSearchPanel"
    CollapseControlID="lblSearchPanel"
    TextLabelID="lblSearchPanel"
    CollapsedText="Search Panel [+]"
    ExpandedText="Search Panel [-]" 
    ExpandDirection="Vertical" /> 
  <br />
     
  <%-- grid --%>
  <asp:UpdatePanel ID="udpSummary" runat="server">
  <ContentTemplate> 
      
    <UserDefined:CustomGridview id="gvwSummary" runat="server" 
                  DataSourceID="dtsSummary" 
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
       <asp:TemplateField HeaderText="Sys Desc" SortExpression="System_Description" ItemStyle-Width ="150px">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkSystemDesc"    Target="_self"  runat ="server" navigateurl="" text='<%# Bind("System_Description") %>' Width="240px"/> 
              <asp:HiddenField  ID="txtSystemCode"                        runat="server"  Value='<%# Bind("System_Code") %>'/>
              <asp:HiddenField  ID="txtCompanyCode"                        runat="server"  Value='<%# Bind("Company_Code") %>'/>
              <asp:HiddenField  ID="txtNavigateUrl"                   runat="server"  Value='<%# Bind("Navigate_Url") %>'/>
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="Company" SortExpression="System_CompanyName" ItemStyle-Width ="100px">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkSystemCompany" Target="_self"  runat="server" navigateurl="" Text='<%# Bind("System_CompanyName") %>'  Width="150px" />
          </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Not Sent" SortExpression="NotSent_Count" ItemStyle-Width ="100px">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkNotSentCount" Target="_self"  runat="server" navigateurl="" Text='<%# Bind("NotSent_Count") %>'  Width="100px" />
          </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Pending" SortExpression="Pending_Count" ItemStyle-Width ="100px">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkPendingCount" Target="_self"  runat="server" navigateurl="" Text='<%# Bind("Pending_Count") %>'  Width="100px" />
          </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Rejected" SortExpression="Rejected_Count" ItemStyle-Width ="100px">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkRejectedCount" Target="_self"  runat="server" navigateurl="" Text='<%# Bind("Rejected_Count") %>'  Width="100px" />
          </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Condition" SortExpression="ApprovalCondition_Desc" ItemStyle-Width ="120px">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkCondition" Target="_self"  runat="server" navigateurl="" Text='<%# Bind("Approval_Condition_Description") %>'  Width="130px" />
          </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Approver 1" SortExpression="Approver1_ByName" ItemStyle-Width ="120px">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkApprover1ByName" Target="_self"  runat="server" navigateurl="" Text='<%# Bind("Approver1_ByName") %>'  Width="130px" />
          </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Approver 2" SortExpression="Approver2_ByName" ItemStyle-Width ="120px">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkApprover2ByName" Target="_self"  runat="server" navigateurl="" Text='<%# Bind("Approver2_ByName") %>'  Width="130px" />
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
  <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="udpSummary">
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

