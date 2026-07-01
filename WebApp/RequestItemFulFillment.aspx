<%@ Page Title="" Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeFile="RequestItemFulfillment.aspx.vb" Inherits="RequestItemFulFillment" ValidateRequest="false"  %>
<%@ Register Src="~/controls/TextboxPopup.ascx" TagName="GridPopup" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/ShowPopup.ascx"              TagName="ShowPopup"              TagPrefix="UserDefined" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" Runat="Server">

 <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select Server --%>
  <asp:ObjectDataSource ID="dtsFulfillments" runat="server" TypeName="RequestItemManager" SelectMethod="GetRequestItemListForFulFillment" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:ControlParameter ControlID="txtSearchEmpID"   Name="rStrEmployeeID"     Type="String" />
      <asp:ControlParameter ControlID="txtSearchEmpName"  Name="rStrEmployeeName"   Type="String" />
      <asp:Parameter DefaultValue =""      Name="rStrItemCode"       Type="String" />
      <asp:ControlParameter ControlID="txtSearchItemDesc"       Name="rStrItemDesc"       Type="String" />
      <asp:ControlParameter ControlID="txtRequestStatus"       Name="rStrRequestStatus"       Type="String" />
      <asp:ControlParameter ControlID="txtRequestDetailStatus"       Name="rStrRequestDetailStatus"       Type="String" />
       <asp:QueryStringParameter Name="rBlnFilterByItemProvider" DefaultValue="true" Type="Boolean" />
      <asp:Parameter                                          Name="rObjMessage"        Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>

   <%-- buttons --%>
 <div class="buttons">
   
     <asp:Label ID="lblPageTitle" runat="server" Text="Browse" CssClass="cssScreenTitle"/> 
     <asp:HiddenField ID="txtRequestDetailStatus" runat="server"  />
     <asp:HiddenField ID="txtRequestStatus" runat="server"  />
 </div>
 <br /><br /> 

  <%-- search --%>
  <asp:Panel ID="pnlSearch" runat="server" CssClass="cssSearchPanel" BorderWidth="1">
    <div class="cssSearchPanelDiv">

      <table  class ="cssSearchPanelTitle">
      <tr>
        <td><asp:Label runat="server" ID="lblSearchPanel" Text="Search Panel" Font-Bold="true"/></td>
        <td></td>
        <td><asp:Image ID="imgSpinner" runat="server" ImageUrl="~/Images/spinner.gif" style="display:none" /></td>
      </tr>
      </table>               
      <table style="margin-top:10px">
      <tr>
        <td style="width:150px"><asp:Label ID="lblSearchEmpID" runat="server" Text="Employee ID" /></td>
        <td style="width:350px"><asp:TextBox ID="txtSearchEmpID" runat="server" class="cssTextBox" Width="300px" MaxLength="12" /></td>
        <td style="width:30px"></td>
        <td style="width:150px"><asp:Label ID="lblSearchItemDesc" runat="server" Text="Item"/></td>
        <td style="width:350px"><asp:TextBox ID="txtSearchItemDesc" runat="server" class="cssTextBox" Width="300px" MaxLength="50" /></td>
        <td style="width:30px"></td>
        <td></td>
        <td style="width:10px"> &nbsp;</td>
      </tr>
      <tr>
        <td><asp:Label ID="lblSearchEmpName" runat="server" Text="Employee Name" /></td>
        <td><asp:TextBox ID="txtSearchEmpName" runat="server" class="cssTextBox" Width="300px" MaxLength="100" /></td>
        <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td><asp:Button ID="btnSearch" runat="server" Text="Search"  OnClick="btnSearch_Click" class="cssButton"  /></td>
        <td></td>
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
  <asp:UpdatePanel ID="udpFulfillment" runat="server"   >
    <ContentTemplate> 
      <UserDefined:CustomGridview id="gvwFulfillment" runat="server" 
                    DataSourceID="dtsFulfillments" 
                    CellPadding="4"  
                    PagerSettings-Position="Top"                   
                    GridLines="Both" 
                    AllowPaging="True" 
                    PageSize="10"
                    DataKeyNames="Request_SysNo" 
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
          <asp:TemplateField HeaderText="Request No" SortExpression="Request_RefNo" ItemStyle-Width ="120px">
            <ItemTemplate >
                <asp:Label       ID="lblRequestNo"     runat="server"  Text='<%# Eval("Request_RefNo") %>'      Width="120px"  ToolTip="" />
                <asp:HiddenField ID="txtCompanyCode"   runat="server"  Value='<%# Eval("Company_Code") %>'/>
                <asp:HiddenField ID="txtRequestSysNo"  runat="server"  Value='<%# Eval("Request_SysNo") %>'/>
                <asp:HiddenField ID="txtItemCode"      runat="server"  Value='<%# Eval("Item_Code")%>'/>
                <asp:HiddenField ID="txtEmpID"         runat="server"  Value='<%# Eval("Emp_ID")%>'/> 
            </ItemTemplate>
          </asp:TemplateField> 
          <asp:TemplateField HeaderText="Employee ID" SortExpression="Emp_ID" ItemStyle-Width ="100px">
            <ItemTemplate >
                <asp:Label       ID="lblEmployeeID"  runat="server" Text='<%# Eval("Emp_ID")%>'   Width="100px"   />
            </ItemTemplate>
          </asp:TemplateField> 
          <asp:TemplateField HeaderText="Employee Name" SortExpression="Emp_Name" ItemStyle-Width ="180px">
            <ItemTemplate >
                <asp:Label       ID="lblEmployeeName"     runat="server" Text='<%# Eval("Emp_Name")  %>'      Width="180px"   />
            </ItemTemplate>
          </asp:TemplateField> 
          <asp:TemplateField HeaderText="Item" SortExpression="Item_Desc" ItemStyle-Width ="180px">
            <ItemTemplate >
                <asp:Label       ID="lblItem"     runat="server" Text='<%# Eval("Item_Desc") %>'      Width="180px"   /> 
            </ItemTemplate>
          </asp:TemplateField> 
          <asp:TemplateField HeaderText="Item" SortExpression="RequestItemAction_Desc" ItemStyle-Width ="100px">
            <ItemTemplate >
                <asp:Label       ID="lblRequestAction"     runat="server" Text='<%# Eval("RequestItemAction_Desc")%>'      Width="100px"   /> 
            </ItemTemplate>
          </asp:TemplateField> 
            <asp:TemplateField HeaderText="Details"   HeaderStyle-HorizontalAlign="Center"   ItemStyle-HorizontalAlign="Center" ItemStyle-Width ="180px">
              <ItemTemplate> 
                <asp:Label       ID="lblItemInfo"     runat="server"   Text='<%# Eval("Item_Info")%>'    Width="180px"     />
              </ItemTemplate>
            </asp:TemplateField>    
         <asp:TemplateField HeaderText="View" ItemStyle-Width ="60px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
            <ItemTemplate >
              <asp:LinkButton ID="btnView" Text="View" runat="server" CausesValidation="false" Font-Underline="true" CssClass="cssLink" />  
            </ItemTemplate>
          </asp:TemplateField> 
            <asp:TemplateField HeaderText="Remark"  ItemStyle-Width ="200px">
            <ItemTemplate >
                <asp:TextBox ID="txtRemark"         runat="server"  Width="200px"    class="cssTextBox" MaxLength ="500" /> 
            </ItemTemplate>
          </asp:TemplateField>
        
          <asp:TemplateField HeaderText="Done" ItemStyle-Width ="40px">
            <ItemTemplate >
                <asp:HiddenField ID="txtItemSysNo" runat="server"   OnValueChanged ="txtItemSysNo_OnValueChanged" /> 
                <asp:HiddenField ID="txtEntityGroupCode" runat="server"   value ='<%# Eval("EntityGroup_Code")%>'    /> 
                <UserDefined:GridPopup ID ="gppItem"
                      Popup_URL = "popup_pages/BankTokenList.aspx"
                      Popup_WindowName = "UserWindow"
                      Popup_Width = "800px"
                      Popup_Height = "520px"
                      Popup_Left = "100px"
                      Popup_Top = "100px"
                      Parameter_Value1 = ""
                      Button_CSS = "cssButtonPopUp" 
                      AutoPostBack = "True"    
                      TargetControlID =  "txtItemSysNo"
                      runat = "server" />
              <asp:ImageButton ID = "btnDone" runat="server"  ImageUrl="~/images/gridview/ok.png" OnClick ="btnDone_Click"  CausesValidation="false" />
            
            </ItemTemplate>
          </asp:TemplateField> 
          
        </Columns>  
      </UserDefined:CustomGridview>

      
  <asp:Button runat="server" ID="btnPopupForConfirmFulfillment" style="display: none" />
  <ajaxtoolkit:ModalPopupExtender ID="mpeConfirmFulfillment"  runat="server" TargetControlID="btnPopupForConfirmFulfillment" PopupControlID="pnlConfirmFulfillment" CancelControlID="btnConfirmFulfillmentCancel" BackgroundCssClass="cssPopupModalBackground" />

  <asp:Panel ID="pnlConfirmFulfillment" runat="server" CssClass="cssModalPopup" Style="display: none">
    <table style="width:100%; text-align:left">
    <tr>
      <td style="width:50px"><asp:Image ID="imgConfirmFulfillment" runat="server" ImageUrl="~/images/icons/iconInformation.gif" /></td>
      <td><asp:Label runat="server" ID="lblConfirmFulfillment" Text="Information"/></td>
    </tr>
    </table>
    .............................................................................................................................
    <br /><br />
    <center>
      <asp:Literal runat="server" ID="litConfirmFulfillment" Text="Do you want to proceed with fulfillment of item <ItemDesc> request <RequestRefNo>?"/>
      <asp:HiddenField ID="txtSelectedIndex"         runat="server"  />
      <asp:HiddenField ID="txtRequestSysNoPrint"         runat="server"  />
      <asp:HiddenField ID="txtItemSysNoPrint"         runat="server"  />
      <asp:HiddenField ID="txtItemCodePrint"         runat="server"  />
    </center>
    <div style="text-align: center;">
      <br><br>
      <asp:Button ID="btnConfirmFulfillmentOK" runat="server" Text="OK" class="cssButton" OnClick="btnConfirmFulfillmentOK_Click" />
      <asp:Button ID="btnConfirmFulfillmentCancel" runat="server" Text="Cancel" class="cssButton" />
    </div>
  </asp:Panel>
 
    </ContentTemplate>
  <Triggers>
    <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
  </Triggers>
  </asp:UpdatePanel>     
 
    
       
  
  <!-- success aproval -->
  <asp:Button runat="server" ID="btnPopupForFulfillmentDone" style="display: none" />
  <ajaxtoolkit:ModalPopupExtender ID="mpeFulfillmentDone"  runat="server" TargetControlID="btnPopupForFulfillmentDone" PopupControlID="pnlFulfillmentDone" BackgroundCssClass="cssPopupModalBackground" />

  <asp:Panel ID="pnlFulfillmentDone" runat="server" CssClass="cssModalPopup" Style="display: none">
    <table style="width:100%; text-align:left">
    <tr>
      <td style="width:50px"><asp:Image ID="imgFulfillmentDone" runat="server" ImageUrl="~/images/icons/iconInformation.gif" /></td>
      <td><asp:Label runat="server" ID="lblFulfillmentDoneTitle" Text="Information"/></td>
    </tr>
    </table>
    .............................................................................................................................
    <br /><br />
    <center>
      <asp:Literal runat="server" ID="litFulfillmentDone" Text="Request's fulfillment is done. Do you want to print?"/>

    </center>
    <div style="text-align: center;">
      <br><br>
      <asp:Button ID="btnFulfillmentDoneOK" runat="server" Text="OK" class="cssButton" OnClick="btnFulfillmentDoneOK_Click" />
      <asp:Button ID="btnFulfillmentDoneCancel" runat="server" Text="Cancel" class="cssButton" />
    </div>
  </asp:Panel> 

   
  
  <%-- animation --%>
  <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="udpFulfillment">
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


