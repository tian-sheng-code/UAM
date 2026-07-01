<%@ Page Title="" Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeFile="AcknowledgementLost.aspx.vb" Inherits="AcknowledgementLost" EnableEventValidation="false"%>
<%@ Register Src="~/controls/TextboxPopup.ascx" TagName="GridPopup" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/ShowPopup.ascx"              TagName="ShowPopup"              TagPrefix="UserDefined" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" Runat="Server">

 <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select Server --%>
  <asp:ObjectDataSource ID="dtsAcknowledgements" runat="server" TypeName="RequestLostManager" SelectMethod="GetRequestLostList" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:ControlParameter ControlID="txtSearchEmpID"          Name="rStrEmployeeID"     Type="String" />
      <asp:ControlParameter ControlID="txtSearchEmpName"        Name="rStrEmployeeName"   Type="String" /> 
      <asp:Parameter                                            Name="rStrItemCode"       Type="String" DefaultValue=""/>
      <asp:ControlParameter ControlID="txtSearchItemDesc"       Name="rStrItemDesc"       Type="String" /> 
      <asp:ControlParameter ControlID="lstSearchItemStatus"     Name="rStrStatusCode"     Type="String" PropertyName="SelectedValue"/>
      <asp:ControlParameter ControlID="txtCheckItemProvider"    Name="rStrItemProvider"   Type="String" DefaultValue=""/>
      <asp:ControlParameter ControlID="txtReportingTo"          Name="rStrReportingToID"   Type="String" DefaultValue=""/>
      <asp:ControlParameter ControlID="txtHOD"                  Name="rStrHODID"            Type="String" DefaultValue=""/>
      <asp:ControlParameter ControlID="txtRequestBy"            Name="rStrRequestBy"        Type="String" DefaultValue=""/>
      <asp:ControlParameter   ControlID="lstSearchStatus"       Name="rStrStatus"         Type="String" DefaultValue="P"/>  
      <asp:Parameter                                            Name="rObjMessage"        Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>

  <%-- RequestLostHead ItemStatus --%>
  <asp:ObjectDataSource ID="dtsItemStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSREQUESTLOSTHEADITEMSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource> 

    
  <%-- RequestLostHead Status --%>
  <asp:ObjectDataSource ID="dtsStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSREQUESTLOSTHEADSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource> 

   <%-- buttons --%>
 <div class="buttons">
   
     <asp:Label ID="lblPageTitle" runat="server" Text="Browse" CssClass="cssScreenTitle"/> 
     <asp:HiddenField ID="txtRequestDetailStatus" runat="server"  />
     <asp:HiddenField ID="txtRequestStatus" runat="server"  />
     <asp:HiddenField ID="txtCheckItemProvider" runat="server" value="1" />
     <asp:HiddenField ID="txtReportingTo" runat="server"  />
     <asp:HiddenField ID="txtHOD" runat="server"  />
     <asp:HiddenField ID="txtRequestBy" runat="server"  />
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
        <td style="width:150px"><asp:Label ID="lblSearchStatus" runat="server" Text="Report Status" /></td>
        <td style="width:350px"><asp:DropDownList ID="lstSearchStatus" runat="server" DataSourceID="dtsStatus" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" /></td>
        <td style="width:30px"></td>
        <td></td>
        <td style="width:10px"> &nbsp;</td>
      <tr>
        <td style="width:150px"><asp:Label ID="lblSearchEmpName" runat="server" Text="Employee Name" /></td>
        <td style="width:350px"><asp:TextBox ID="txtSearchEmpName" runat="server" class="cssTextBox" Width="300px" MaxLength="100" /></td>
        <td style="width:30px"></td>
        <td style="width:150px"><asp:Label ID="lblSearchItemStatus" runat="server" Text="Item Status" /></td>
        <td style="width:350px"><asp:DropDownList ID="lstSearchItemStatus" runat="server" DataSourceID="dtsItemStatus" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" OnDataBound="lst_DataBound"  /></td>
        <td style="width:30px"></td>
        <td></td>
        <td style="width:10px"> &nbsp;</td>
      </tr>
      </tr>
      <tr>
        <td><asp:Label ID="lblSearchItemDesc" runat="server" Text="Item"/></td>
        <td><asp:TextBox ID="txtSearchItemDesc" runat="server" class="cssTextBox" Width="300px" MaxLength="50" /></td>
        <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td><asp:Button ID="btnSearch" runat="server" Text="Search"  OnClick="btnSearch_Click" class="cssButton" CausesValidation="false" /></td>
        <td></td>
      </tr>      
      </table>    
    </div>
  </asp:Panel>
    <ajaxToolkit:CollapsiblePanelExtender ID="cpe" runat="Server"
    TargetControlID="pnlSearch"
    CollapsedSize="40"
    ExpandedSize="160"
    Collapsed="false" ScrollContents="false" 
    ExpandControlID="lblSearchPanel"
    CollapseControlID="lblSearchPanel"
    TextLabelID="lblSearchPanel"
    CollapsedText="Search Panel [+]"
    ExpandedText="Search Panel [-]" 
    ExpandDirection="Vertical" /> 
  <br />
   
  <%-- grid --%>
  <asp:UpdatePanel ID="udpAcknowledgement" runat="server" UpdateMode="Conditional" >
    <ContentTemplate> 
      <UserDefined:CustomGridview id="gvwAcknowledgement" runat="server" 
                    DataSourceID="dtsAcknowledgements" 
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
          <asp:TemplateField HeaderText="Request No" SortExpression="" ItemStyle-Width ="120px" Visible ="false" >
            <ItemTemplate > 
                
            </ItemTemplate>
          </asp:TemplateField> 

          <asp:TemplateField HeaderText="Employee ID" SortExpression="Emp_ID"  >
            <ItemTemplate > 
                <asp:HiddenField ID="txtCompanyCode"    runat="server"  Value='<%# Eval("Company_Code") %>'/>
                <asp:HiddenField ID="txtRequestSysNo"   runat="server"  Value='<%# Eval("Request_SysNo") %>'/>
                <asp:HiddenField ID="txtHandoverSysNo"  runat="server"  Value='<%# Eval("Handover_SysNo")%>'/>
                <asp:HiddenField ID="txtSequence"       runat="server"  Value='<%# Bind("Sequence") %>'/>  
                <asp:HiddenField ID="txtLostSysNo"      runat="server"  Value='<%# Bind("Lost_SysNo")%>'/>
                <asp:HiddenField ID="txtItemSysNo"      runat="server"  Value='<%# Bind("Item_SysNo")%>'/>
                <asp:HiddenField ID="txtCreatedBy"      runat="server"  Value='<%# Bind("Created_By")%>'/>
                <asp:HiddenField ID="txtStatus"      runat="server"  Value='<%# Bind("Status")%>'/>
               
                 <asp:Label       ID="lblEmployeeID"  runat="server" Text='<%# Eval("Emp_ID")%>'   Width="100px"   />
            </ItemTemplate>
          </asp:TemplateField> 

          <asp:TemplateField HeaderText="Employee Name" SortExpression="Emp_Name"  >
            <ItemTemplate >
                <asp:Label       ID="lblEmployeeName"     runat="server" Text='<%# Eval("Emp_Name")  %>'      Width="100px"   />
            </ItemTemplate>
          </asp:TemplateField> 

          <asp:TemplateField HeaderText="Item" SortExpression="Item_Desc"  >
            <ItemTemplate >
                <asp:HiddenField ID="txtItemCode" runat="server" value='<%# Bind("Item_code") %>' />
                <asp:Label       ID="lblItem"     runat="server" Text='<%# Eval("Item_Desc") %>'      Width="180px"   /> 
            </ItemTemplate>
          </asp:TemplateField> 

          <asp:TemplateField HeaderText="Details" SortExpression="Item_Detail" >
            <ItemTemplate >
                <asp:Label       ID="lblItemDetail"     runat="server" Text='<%# Eval("Item_Detail")%>'      Width="180px"   /> 
            </ItemTemplate>
          </asp:TemplateField> 
          
         <asp:TemplateField HeaderText="Item Status" SortExpression="ItemStatus_Desc"    >
              <ItemTemplate > 
                <asp:Label       ID="lblItemStatusDesc"     runat="server" Text='<%# Eval("ItemStatus_Desc")%>'      Width="100px"   /> 
                <asp:HiddenField       ID="txtItemStatusCode"     runat="server" value='<%# Eval("ItemStatus_Code")%>'        /> 
              </ItemTemplate>
            </asp:TemplateField>
             
            <asp:TemplateField HeaderText="Lost\Damage Date" SortExpression="ItemStatus_Date"    >
              <ItemTemplate > 
                <asp:Label       ID="lblStatusDate" runat="server" Width="100px" CssClass="cssTextBox" Text='<%# Eval("ItemStatus_Date")%>'/>
              </ItemTemplate>
            </asp:TemplateField> 

            <asp:TemplateField HeaderText="Remarks" SortExpression="ItemStatus_Remarks"   >
              <ItemTemplate >
                <asp:Panel runat ="server"  ScrollBars ="Auto" Height ="80px" >
               <asp:Label       ID="lblRemarks" runat="server" Text='<%# Eval("ItemStatus_Remarks")%>' Width ="200px"  /> 
               </asp:Panel>
              </ItemTemplate>
            </asp:TemplateField>  
          <asp:TemplateField HeaderText="Action" ItemStyle-Width ="40px">
            <ItemTemplate >
               <asp:ImageButton ID = "btnApprove" runat="server"  ImageUrl="~/images/gridview/ok.png"   OnClick ="btnApprove_Click"  CausesValidation="false" />
               <asp:ImageButton ID = "btnReject" runat="server"  ImageUrl="~/images/gridview/cancel.png"   OnClick ="btnReject_Click" CausesValidation="true"  />      
            </ItemTemplate>
          </asp:TemplateField> 
          
        </Columns>  
      </UserDefined:CustomGridview>

   <%-- Confirm Acknowledgement --%>   
  <asp:Button runat="server" ID="btnPopupForConfirmAcknowledgement" style="display: none" />
  <ajaxtoolkit:ModalPopupExtender ID="mpeConfirmAcknowledgement"  runat="server" TargetControlID="btnPopupForConfirmAcknowledgement" PopupControlID="pnlConfirmAcknowledgement" CancelControlID="btnConfirmAcknowledgementCancel" BackgroundCssClass="cssPopupModalBackground" />

  <asp:Panel ID="pnlConfirmAcknowledgement" runat="server" CssClass="cssModalPopup"  >
    <table style="width:100%; text-align:left">
    <tr>
      <td style="width:50px"><asp:Image ID="imgConfirmAcknowledgement" runat="server" ImageUrl="~/images/icons/iconInformation.gif" /></td>
      <td><asp:Label runat="server" ID="lblConfirmAcknowledgement" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.Information, "Information")%>'/></td>
    </tr>
    </table>
    .............................................................................................................................
    <br /><br />
    <center>
      <asp:Literal runat="server" ID="litConfirmAcknowledgement" Text="Do you want to proceed with Acknowledgement of <ItemStatus> item - <ItemDesc>?"/>
      <asp:HiddenField ID="txtConfirmSelectedIndex"  runat="server"  />
      <asp:HiddenField ID="txtConfirmStatus"         runat="server"  /> 
    </center>
    <div style="text-align: center;">
      <br><br>
      <asp:Button ID="btnConfirmAcknowledgementApprove" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonOK, "OK")%>' class="cssButton" OnClick="btnConfirmAcknowledgementApprove_Click" />
      <asp:Button ID="btnConfirmAcknowledgementReject" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonOK, "OK")%>' class="cssButton" OnClick="btnConfirmAcknowledgementReject_Click" />
      <asp:Button ID="btnConfirmAcknowledgementCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel")%>' class="cssButton" />
    </div>
  </asp:Panel>
 
  <%-- Confirmation auto create request --%>
 <asp:Button runat="server" ID="btnPopupForAutoCreateRequest" style="display: none" />
  <ajaxtoolkit:ModalPopupExtender ID="mpeAutoCreateRequest"  runat="server" TargetControlID="btnPopupForAutoCreateRequest" PopupControlID="pnlAutoCreateRequest"  CancelControlID ="btnAutoCreateRequestCancel"  BackgroundCssClass="cssPopupModalBackground" />

  <asp:Panel ID="pnlAutoCreateRequest" runat="server" CssClass="cssModalPopup"  >
    <table style="width:100%; text-align:left">
    <tr>
      <td style="width:50px"><asp:Image ID="Image2" runat="server" ImageUrl="~/images/icons/iconInformation.gif" /></td>
      <td><asp:Label runat="server" ID="lblAutoCreateRequestTitle" Text="Confirmation"/></td>
    </tr>
    </table>
    .............................................................................................................................
    <br /><br />
    <center>
      <asp:Literal runat="server" ID="litAutoCreateRequest" Text=""/> 
    </center>
    <div style="text-align: center;">
      <br><br>
      <asp:Button ID="btnAutoCreateRequestOK" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonOK, "OK")%>' class="cssButton"   OnClick ="btnAutoCreateRequestOK_Click" /> 
      <asp:Button ID="btnAutoCreateRequestCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel , "Cancel")%>' class="cssButton"   /> 
    </div>
  </asp:Panel>

 <%-- Complete Acknowledgement Process --%>
 <asp:Button runat="server" ID="btnPopupForCompleteAcknowledgement" style="display: none" />
  <ajaxtoolkit:ModalPopupExtender ID="mpeCompleteAcknowledgement"  runat="server" TargetControlID="btnPopupForCompleteAcknowledgement" PopupControlID="pnlCompleteAcknowledgement" OkControlID="btnCompleteAcknowledgementOK" BackgroundCssClass="cssPopupModalBackground" />

  <asp:Panel ID="pnlCompleteAcknowledgement" runat="server" CssClass="cssModalPopup"  >
    <table style="width:100%; text-align:left">
    <tr>
      <td style="width:50px"><asp:Image ID="Image1" runat="server" ImageUrl="~/images/icons/iconInformation.gif" /></td>
      <td><asp:Label runat="server" ID="lblCompleteAcknowledgementTitle" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.Information, "Information")%>'/></td>
    </tr>
    </table>
    .............................................................................................................................
    <br /><br />
    <center>
      <asp:Literal runat="server" ID="litCompleteAcknowledgement" Text=""/>
      <asp:HiddenField ID="txtCompleteAcknowledgementRequestSysNo"         runat="server"  /> 
    </center>
    <div style="text-align: center;">
      <br><br>
      <asp:Button ID="btnCompleteAcknowledgementOK" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonOK, "OK")%>' class="cssButton"   /> 
    </div>
  </asp:Panel>



    </ContentTemplate>
  <Triggers>
    <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
  </Triggers>
  </asp:UpdatePanel>        
  
    
  
  <%-- animation --%>
  <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="udpAcknowledgement">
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

