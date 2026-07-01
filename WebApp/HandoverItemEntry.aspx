<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeFile="HandoverItemEntry.aspx.vb" Inherits="HandoverItemEntry" ValidateRequest="false" EnableEventValidation ="false"  %>
<%@ Register Src="~/controls/ShowPopup.ascx"    TagName="ShowPopup" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/TextboxPopup.ascx" TagName="GridPopup" TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select, insert, delete, update Handover Item --%>
  <asp:ObjectDataSource ID="dtsHandoverItem" runat="server" DataObjectTypeName="HandoverItem" TypeName="HandoverItemManager" 
      SelectMethod="GetHandoverItem"
      InsertMethod="InsertUpdateHandoverItem" 
      UpdateMethod="InsertUpdateHandoverItem" 
      DeleteMethod="UpdateHandoverItemStatus" >
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrHandoverSysNo"  QueryStringField="id"   Type="String" />
      <asp:Parameter            Name="rObjMessage"        Direction="ReturnValue" Type="Object" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
  <asp:ObjectDataSource ID="dtsHandoverItemDetails" runat="server" SelectMethod="GetHandoverItemDetails" TypeName="HandoverItemManager" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrHandoverSysNo"  QueryStringField="id"   Type="String" />
      <asp:Parameter            Name="rObjMessage"        Direction="ReturnValue" Type="Object" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
  <asp:ObjectDataSource ID="dtsUserItemProviderList" runat="server" SelectMethod="GetUserItemProviderList" TypeName="UserManager">
    <SelectParameters>
      <asp:ControlParameter ControlID="txtUserID" Name="rStrUserID" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

   <asp:ObjectDataSource ID="dtsHandoverItemDetailStatusList" runat="server" SelectMethod="GetSYS_HandoverItemDetailStatus" TypeName="MasterManager">
    <SelectParameters>  
        <asp:QueryStringParameter Name="rStrCode"  DefaultValue=""  Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
  <asp:HiddenField ID="txtUserID" runat="server" /> 
  <asp:HiddenField ID="txtExitClearance" runat="server" />
  <UserDefined:CustomFormView ID="frmHandoverItem" runat="server" DataSourceID="dtsHandoverItem" Width="100%">

    <%-- insert item template --%>
    <InsertItemTemplate>
    
      <asp:HiddenField ID="txtCompanyCode"        runat="server"  Value='<%# Bind("Company_Code") %>' />   
      <asp:HiddenField ID="txtSaveNew"            runat="server" />      
      <asp:HiddenField ID="txtHandoverSysNo"      runat="server" />     
      <asp:HiddenField ID="txtItemProviderCode"   runat="server" />  
      <asp:HiddenField ID="txtCanPrint"             runat="server"  Value ="0"/>

       <%-- buttons --%>
     <div class="buttons">
        
        <asp:Label ID="lblPageTitle" runat="server" Text="Detail" CssClass="cssScreenTitle"/> 
        <asp:Button ID="btnSaveHandoverItem"    runat="server" CommandName="Insert" Text="Save"       class="cssButton"       />
        <asp:Button ID="btnSaveNewHandoverItem" runat="server" CommandName="Insert" Text="Save & New" class="cssButtonMid"    CommandArgument="SaveNew"  style="display:none" />
        <asp:Button ID="btnViewRequest" runat="server" Width="100px" Text="View Request"  OnClick="btnViewRequest_Click" class="cssButtonPopUpDisabled" Enabled="false"  CausesValidation="false" />
        <asp:Button ID="btnViewApprovalHistory" runat="server"                      Text="View Request Approval"  OnClick="btnViewHistory_Click" class="cssButtonSemiLong" Enabled="false"  CausesValidation="false" />
        <asp:Button ID="btnCloseHandoverItem"   runat="server" CommandName="Cancel" Text="Close"      class="cssButton"       OnClick="btnCloseHandoverItem_Click" CausesValidation="False" />
      </div>      
          
         <br /><br />  
           
      <table width="100%">
        <tr>
          <td class="cssLabel"><asp:label ID="lblRequestRefNo" runat="server" Text="Request From"/></td>
          <td style="width:250px">
            <asp:TextBox ID="txtRequestRefNo" runat="server" Width="150px" class="cssTextBoxReadOnly" ReadOnly="True" AutoPostBack="true" />
            <asp:HiddenField ID="txtRequestSysNo" runat="server" OnValueChanged="txtRequestSysNo_OnValueChanged" />
            <asp:HiddenField ID="txtRequestItemStatus" runat="server" />
            <UserDefined:GridPopup ID ="gppRequestItem"
              Popup_URL = "popup_pages/RequestItemList.aspx"
              Popup_WindowName = "UserWindow"
              Popup_Width = "800px"
              Popup_Height = "520px"
              Popup_Left = "100px"
              Popup_Top = "100px"
              Parameter_Value1 = ""
              Button_CSS = "cssButtonPopUp"
              AutoPostBack = "True"    
              TargetControlID = "ctl00_cphBody_frmHandoverItem_txtRequestSysNo"  
              runat = "server" Visible ="false" />

          </td>
          <td style="width:50px"></td> 
          <td class="cssLabel"><asp:label ID="lblItemProvider" runat="server" Text="Item Provider"/></td>
          <td style="width:250px">
            <asp:DropDownList ID="lstItemProvider" runat="server" DataSourceID="dtsUserItemProviderList" DataTextField="ItemProvider_Desc" DataValueField="ItemProvider_Code" OnSelectedIndexChanged="lstItemProvider_SelectedIndexChanged" AutoPostBack="True" Width="350px" class="cssDropdown"/>
          </td>        
        </tr>


        <tr>
          <td class="cssLabel"><asp:label ID="lblEmployeeName" runat="server" Text="Employee Name"/></td>
          <td>
            <asp:TextBox ID="txtEmployeeID" runat="server" Width="350px" class="cssTextBoxReadOnly" ReadOnly="true" />
          </td>
          <td></td> 
          <td class="cssLabel"><asp:label ID="lblEmployeeID" runat="server" Text="Employee ID"/></td>
          <td>
            <asp:TextBox ID="txtEmployeeName" runat="server" Width="350px" class="cssTextBoxReadOnly" ReadOnly="true"/>
          </td>        
        </tr>
        <tr>
          <td class="cssLabel"><asp:label ID="lblCompany" runat="server" Text="Company"/></td>
          <td>
            <asp:TextBox ID="txtCompanyName" runat="server" Width="350px" class="cssTextBoxReadOnly" ReadOnly="true"/>
          </td>
          <td></td> 
          <td class="cssLabel"><asp:label ID="lblDepartment" runat="server" Text="Department"/></td>
          <td>
            <asp:TextBox ID="txtDepartmentName" runat="server" Width="350px" class="cssTextBoxReadOnly" ReadOnly="true"/>
          </td>        
        </tr>      
        <tr>
          <td class="cssLabel"><asp:label ID="lblReportingTo" runat="server" Text="Reporting To"/></td>
          <td>
            <asp:TextBox ID="txtReportingToName" runat="server" Width="350px" class="cssTextBoxReadOnly" ReadOnly="true"/>
          </td>
          <td></td> 
          <td class="cssLabel"><asp:label ID="lblHOD" runat="server" Text="HOD"/></td>
          <td>
            <asp:TextBox ID="txtHODName" runat="server" Width="350px" class="cssTextBoxReadOnly" ReadOnly="true"/>
          </td>        
        </tr>
        <tr>
          <td class="cssLabel"><asp:label ID="lblItemRequiredDate" runat="server" Text="Item Required Date"/></td>
          <td>
            <asp:TextBox ID="txtItemRequiredDate" runat="server" Width="150px" CssClass="cssTextBox" Text='<%# Bind("ItemRequired_Date")%>'/>
            <ajaxToolkit:CalendarExtender ID="cexItemRequiredDate" runat="server" PopupButtonID="imgItemRequiredDate"
              TargetControlID="txtItemRequiredDate" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
            <asp:Image ID="imgItemRequiredDate" ImageUrl="~/images/calendar/calendar.jpg" runat="server" />
            <asp:CustomValidator ID="cfvItemRequiredDate" runat="server" ErrorMessage="Invalid date" 
              Display= "None" ControlToValidate="txtItemRequiredDate" />
            <ajaxToolkit:ValidatorCalloutExtender ID="vceItemRequiredDate" 
              runat="Server" TargetControlID="cfvItemRequiredDate" HighlightCssClass="cssTextBoxError" Width="200px" 
              WarningIconImageUrl="~/images/icons/iconwarning.gif" 
              CloseImageUrl="~/images/icons/iconclose.gif"  />
          </td>
          <td></td> 
          <td class="cssLabel"><asp:label ID="lblPurchaseFormPrintedDate" runat="server" Text="Purchase Form Printed Date"/></td>
          <td>
            <asp:TextBox ID="txtPurchaseFormPrintedDate" runat="server" Width="150px" class="cssTextBoxReadOnly" ReadOnly="true" Text='<%# Bind("PurchaseFormPrinted_Date")%>'/>
          </td>        
        </tr>
      </table>   
      <br />
      <br />
      
      <asp:UpdatePanel ID="udpItemDetails" runat="server" UpdateMode="Conditional">
        <ContentTemplate> 

          <%-- Item Details --%>
          <%-- button --%>
          <table cellpadding="0px" cellspacing="0px" style="margin-bottom:5px">
          <tr style="height:30px">
            <td style="width:100%; vertical-align:bottom">
              <asp:Label ID="lblItemDetails" runat="server" Text="Item Details" CssClass="cssScreenTitle"/>
            </td>
            <td style = "width:100px">&nbsp;</td>
            <td style="text-align:right">
              <asp:Button ID="btnAddNewItemDetails" runat="server" Text="Add Item" class="cssButton" OnClick="btnAddNewItemDetails_Click" CausesValidation="True" Visible="False"/>
            </td>
            <td style="width:100px; text-align:center"></td>
          </tr>
          </table>
          
 
                      
                      
          <UserDefined:CustomGridview id="gvwHandoverItemDetails" runat="server" 
                        CellPadding="4"  
                        PagerSettings-Position="Top"                   
                        GridLines="Both" 
                        AllowPaging="True" 
                        PageSize="20"
                        DataKeyNames="Sequence" 
                        AllowSorting="False"
                        EmptyDataText="There is no item"                                           
                        AutoGenerateColumns="false"                                                                                 
                        CssClass="cssGridView" 
                        HeaderStyle-CssClass="cssGridViewHeader" 
                        RowStyle-CssClass="cssGridViewRow"
                        AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                        PagerStyle-CssClass="cssGridPager"
                        EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                        OnPreRender="gvwHandoverItemDetails_PreRender"   width="100%"
                        >            
            <Columns>
              <asp:TemplateField HeaderText="No." ItemStyle-Width ="10px" >
                <ItemTemplate >
                  <asp:Label ID="lblSequence" runat="server" Text='<%# Bind("Sequence") %>'/>
                </ItemTemplate>
              </asp:TemplateField> 
              <asp:TemplateField HeaderText="Item"  ItemStyle-Width ="150px" >
                <ItemTemplate >
                  <asp:HiddenField ID="txtItemCode" runat="server" Value='<%# Bind("Item_Code") %>'  />
                   
                  <asp:Label ID="lblItemDescription" runat="server" Text ='<%# Bind("Item_Description")%>'     />
                   
                </ItemTemplate>
              </asp:TemplateField>  
              
              <asp:TemplateField HeaderText="Item Remarks" ItemStyle-Width ="200px">
                <ItemTemplate >
                  <asp:TextBox ID="txtItemRemarks" runat="server" Text='<%# Bind("Item_Remark") %>'  Height="50px" Width="95%" TextMode="MultiLine" class="cssTextBox"/>
                </ItemTemplate>
              </asp:TemplateField>
              
              <asp:TemplateField HeaderText="Item Info" Visible="true" ItemStyle-Width ="180px">
                <ItemTemplate >
                  <asp:HiddenField ID="txtItemSysNo" runat="server" OnValueChanged="txtItemSysNo_OnValueChanged"  value ='<%# Bind("Item_SysNo") %>'  /> 
                  <asp:HiddenField ID="txtEntityGroupCode" runat="server"  value ='<%# Bind("Entity_Group_Code")%>' /> 
                  <asp:HiddenField ID="txtMobilePlanSysNo" runat="server" value ='<%# Bind("MobilePlan_SysNo") %>' /> 
                  <asp:Label ID="lblItemInfo" runat="server" Text ='<%# Bind("Item_Info") %>'     />
                  <asp:HiddenField ID="hdnItemInfo" runat="server" Value='<%# Bind("Item_Info")%>'  />
                </ItemTemplate>
              </asp:TemplateField>
              
              <asp:TemplateField HeaderText="Quantity"   Visible ="false" >
                <ItemTemplate >
                  <asp:TextBox ID="txtQuantity"  runat="server" Text='<%# Bind("Quantity") %>' MaxLength="2"  class="cssTextBox" />
                  <%-- Quantity Validation --%>
                  <asp:RequiredFieldValidator ID="rfvQuantity" runat="server" ControlToValidate="txtQuantity" ErrorMessage="Please enter Quantity" Display="None" />
                  <ajaxToolkit:ValidatorCalloutExtender ID="vceQuantity" runat="Server" TargetControlID="rfvQuantity" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
                  <ajaxToolkit:FilteredTextBoxExtender ID="ftxQuantity" runat="server" FilterMode="ValidChars" FilterType="Numbers" TargetControlID="txtQuantity" />
                </ItemTemplate>
              </asp:TemplateField> 
              <asp:TemplateField HeaderText="Status"  ItemStyle-Width ="130px">
                <ItemTemplate >
                  <asp:HiddenField ID="txtItemDetailStatus" runat="server" Value='<%# Bind("ItemDetail_Status") %>'   />
                  <asp:DropDownList ID="lstItemDetailStatus" runat="server"    DataSourceID="dtsHandoverItemDetailStatusList" DataTextField="Description" DataValueField="Code"  class="cssDropdown" AppendDataBoundItems="True" OnSelectedIndexChanged="lstItemDetailStatus_SelectedIndexChanged" AutoPostBack="True"  width="100%" > </asp:DropDownList> 
                  <asp:RequiredFieldValidator ID="rfvItemDetailStatus" runat="server" ControlToValidate="lstItemDetailStatus" ErrorMessage="Please select handover item status" Display="None" />
                  <ajaxToolkit:ValidatorCalloutExtender ID="vceRfvItemDetailStatus" runat="server" TargetControlID="rfvItemDetailStatus" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
                </ItemTemplate>
              </asp:TemplateField> 
              <asp:TemplateField HeaderText="Date"   ItemStyle-Width ="110px" >
                <ItemTemplate >
                  <asp:TextBox ID="txtStatusDate" runat="server" Text='<%# Bind("Status_Date") %>' class="cssTextBoxReadOnly" Width="80px" ReadOnly="true" />
                  <ajaxToolkit:CalendarExtender ID="cexStatusDate" runat="server" PopupButtonID="imgCalendarImage" TargetControlID="txtStatusDate" CssClass="cssCal" Enabled ="false"  />
                  <asp:Image ID="imgCalendarImage" ImageUrl="~/images/calendar/calendar.jpg" runat="server" Visible="False"/>
                  <asp:CustomValidator ID="cvStatusDate" runat="server" ErrorMessage="Invalid Date" Display= "None" ControlToValidate="txtStatusDate" />
                  <ajaxToolkit:ValidatorCalloutExtender ID="vceStatusDate" runat="Server" TargetControlID="cvStatusDate" HighlightCssClass="cssTextBoxError"  WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif"  />
                </ItemTemplate>
              </asp:TemplateField>
              <asp:TemplateField HeaderText="Status Remarks" ItemStyle-Width ="200px">
                <ItemTemplate >
                  <asp:TextBox ID="txtStatusRemarks" runat="server" Text='<%# Bind("Status_Remark") %>'  Height="50px" Width="95%" TextMode="MultiLine" class="cssTextBox"  />
                </ItemTemplate>
              </asp:TemplateField>
              <asp:TemplateField HeaderText="Select Asset" ItemStyle-Width ="20px" Visible="true" ItemStyle-HorizontalAlign ="Center" >
                <ItemTemplate >
                  <UserDefined:GridPopup ID ="gppItem"
                      Popup_URL = "popup_pages/MobilePhoneList.aspx"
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
                </ItemTemplate>
              </asp:TemplateField>
              <asp:TemplateField HeaderText=""  HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-Width ="10px">
                <HeaderTemplate >
                  <asp:ImageButton ID="btnMultipleDelete" runat="server" ImageUrl="~/images/gridview/delete.png" OnClick ="btnMultipleDeleteItem_Click" CausesValidation="False" />                  
                </HeaderTemplate>
                <ItemTemplate >
                  <asp:Checkbox ID="chkDeleteSelected" runat="server"  Width="20px" />
                </ItemTemplate>
              </asp:TemplateField>             
            </Columns>  
          </UserDefined:CustomGridview>
       
          
          <!-- Confirmation popup -->     
          <asp:Button runat="server" ID="btnHiddenChangeItemProvider" style="display: none" />
          <ajaxtoolkit:ModalPopupExtender ID="mpeChangeItemProviderConfirmation" runat="server" TargetControlID="btnHiddenChangeItemProvider" PopupControlID="pnlChangeItemProviderConfirmation" BackgroundCssClass="cssPopupModalBackground" />

          <asp:Panel ID="pnlChangeItemProviderConfirmation" runat="server" CssClass="cssModalPopup" Style="display: none">
            <table style="width:100%; text-align:left">
            <tr>
              <td style="width:50px"><asp:Image runat="server" ID="imgChangeItemProvider" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
              <td><asp:Label runat="server" ID="lblChangeItemProviderTitle" Text="Confirmation"/></td>
            </tr>
            </table>
            .............................................................................................................................
            <br />
            <center><asp:Literal runat="server" ID="litChangeItemProviderConfirmation" Text="Changing Item Provider will replace the existing Item Details. </br>Do you want to continue?"/></center>
            <div style="text-align: center;">
              <br><br>
              <asp:Button ID="btnChangeItemProviderOK"      runat="server" Text="OK"     class="cssButton" OnClick="btnChangeItemProviderOK_Click"     CausesValidation="False"  />
              <asp:Button ID="btnChangeItemProviderCancel"  runat="server" Text="Cancel" class="cssButton" OnClick="btnChangeItemProviderCancel_Click" />
            </div>
          </asp:Panel>  
          
          <!-- Delete Item Details Confirmation popup -->     
          <asp:Button runat="server" ID="btnHiddenMultipleDelete" style="display: none" />
          <ajaxtoolkit:ModalPopupExtender ID="mpeMultipleDeleteConfirmation"  runat="server" TargetControlID="btnHiddenMultipleDelete" PopupControlID="pnlMultipleDeleteConfirmation" CancelControlID="btnMultipleDeleteCancel" BackgroundCssClass="cssPopupModalBackground" />

          <asp:Panel ID="pnlMultipleDeleteConfirmation" runat="server" CssClass="cssModalPopup" Style="display: none">
            <table style="width:100%; text-align:left">
            <tr>
              <td style="width:50px"><asp:Image runat="server" ID="imgMultipleDelete" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
              <td><asp:Label runat="server" ID="lblMultipleDeleteTitle" Text="Confirmation"/></td>
            </tr>
            </table>
            .............................................................................................................................
            <br /><br />
            <center><asp:Literal runat="server" ID="litMultipleDeleteConfirmation" Text="Do you want to delete selected record?"/></center>
            <div style="text-align: center;">
              <br><br>
              <asp:Button ID="btnMultipleDeleteOK"     runat="server" Text="Delete" class="cssButton" OnClick="btnMultipleDeleteOK_Click" CausesValidation="False"/>
              <asp:Button ID="btnMultipleDeleteCancel" runat="server" Text="Cancel" class="cssButton" />
            </div>
          </asp:Panel>
          
        </ContentTemplate>
        <Triggers>
          <asp:AsyncPostBackTrigger ControlID="lstItemProvider"       EventName="SelectedIndexChanged" />
          <asp:AsyncPostBackTrigger ControlID="btnAddNewItemDetails"  EventName="Click" />
          <asp:AsyncPostBackTrigger ControlID="txtRequestRefNo"  EventName="TextChanged" />
        </Triggers>
      </asp:UpdatePanel> 
      
  

    </InsertItemTemplate>
 
     <%-- edit item template --%>
    <EditItemTemplate>
    
      <asp:HiddenField ID="txtCompanyCode"        runat="server" Value='<%# Bind("Company_Code") %>' />   
      <asp:HiddenField ID="txtSaveNew"            runat="server" />
      <asp:HiddenField ID="txtSectionID"          runat="server" Value='<%# Bind("Section_ID") %>'/>
      <asp:HiddenField ID="txtHandoverSysNo"      runat="server" Value='<%# Bind("Handover_SysNo") %>'/>           
      <asp:HiddenField ID="txtRequestSysNo"       runat="server" Value='<%# Bind("Request_SysNo") %>'/>
      <asp:HiddenField ID="txtItemProviderCode"   runat="server" Value='<%# Bind("ItemProvider_Code") %>'/>
      <asp:HiddenField ID="txtStatus"             runat="server" Value='<%# Bind("Status") %>'/>
      <asp:HiddenField ID="txtCanPrint"           runat="server"  Value ="1"/>
      
        
       <%-- buttons --%>
     <div class="buttons">
        
        <asp:Label ID="lblPageTitle" runat="server" Text="Detail" CssClass="cssScreenTitle"/>      
        <asp:Button ID="btnLockModeHandoverItem"      runat="server"                      Text="Edit Mode"            class="cssButtonMid"     CommandArgument="View" OnClick="btnLockModeHandoverItem_Click" CausesValidation="False"/>
        <asp:Button ID="btnSaveHandoverItem"          runat="server" CommandName="Update" Text="Save"                 class="cssButton"/>
        <asp:Button ID="btnSaveNewHandoverItem"       runat="server" CommandName="Update" Text="Save & New"           class="cssButtonMid"  CommandArgument="SaveNew" style="display:none"/>
        <asp:Button ID="btnDeleteHandoverItem"        runat="server" CommandName="Delete" Text="Delete"               class="cssButton"     />      
        <asp:Button ID="btnPrintHandoverForm"         runat="server"                      Text="Print Handover Form"  class="cssButtonLong" OnClick="btnPrintHandoverForm_Click" />
        <asp:Button ID="btnPrintPurchaseForm"         runat="server"                      Text="Print Purchase Form"  class="cssButtonLong" OnClick="btnPrintPurchaseForm_Click" />
        <asp:Button ID="btnUnlockPurchaseForm"        runat="server"                      Text="Unlock Purchase Form" class="cssButtonLong" OnClick="btnUnlockPurchaseForm_Click" />
        <asp:Button ID="btnViewRequest"               runat="server" Text="View Request"  OnClick="btnViewRequest_Click" class="cssButtonMid" CausesValidation="false" />
        <asp:Button ID="btnViewApprovalHistory"       runat="server"                      Text="View Request Approval" Class="cssButtonSemiLong"  OnClick="btnViewHistory_Click" CausesValidation="false" />
        <asp:Button ID="btnAddNewHandoverItem"        runat="server"                      Text="Add New"              class="cssButton"     OnClick="btnAddNewHandoverItem_Click" style="display:none"/>
        <asp:Button ID="btnAuditHandoverItem"         runat="server"                      Text="Audit"                class="cssButton"     OnClick="btnAuditHandoverItem_Click" Style="display: none"/>
        <asp:Button ID="btnCloseHandoverItem"         runat="server" CommandName="Cancel" Text="Close"                class="cssButton"     OnClick="btnCloseHandoverItem_Click" CausesValidation="False" />
       
           </div>
         <br /><br />       

      <table width="100%">
        <tr>
          <td class="cssLabel"><asp:label ID="lblHandoverRefNo" runat="server" Text="Handover Form"/></td>
          <td style="width:250px">
            <asp:TextBox ID="txtHandoverRefNo" runat="server" Text='<%# Bind("Handover_RefNo") %>' Width="150px" class="cssTextBoxReadOnly" ReadOnly="true"/>
          </td>
          <td style="width:50px"></td> 
          <td class="cssLabel"><asp:label ID="lblDate" runat="server" Text="Date"/></td>
          <td style="width:250px">
            <asp:TextBox ID="txtCreationDate" runat="server" Text='<%# Bind("Creation_date") %>' Width="100px" class="cssTextBoxReadOnly" ReadOnly="True"/>          
            <asp:label ID="lblSpace" runat="server" Text="" Width="30px" />
            <asp:label ID="lblStatus" runat="server" Text="Status" Width="50px" Style="vertical-align:top" />
            <asp:TextBox ID="txtStatusDesc" runat="server" Text='<%# Bind("Status_Desc") %>' Width="150px" class="cssTextBoxReadOnly" ReadOnly="True"/> 
          </td>        
        </tr>
        <tr>
          <td class="cssLabel"><asp:label ID="lblRequestRefNo" runat="server" Text="Request Form"/></td>
          <td>
            <asp:TextBox ID="txtRequestRefNo" runat="server" Text='<%# Bind("Request_RefNo") %>' Width="150px" class="cssTextBoxReadOnly" ReadOnly="true"/>
            
          </td>
          <td></td> 
          <td class="cssLabel"><asp:label ID="lblItemProvider" runat="server" Text="Item Provider"/></td>
          <td>
            <asp:TextBox ID="txtItemProvider" runat="server" Text='<%# Bind("ItemProvider_Desc") %>' Width="350px" class="cssTextBoxReadOnly" ReadOnly="True" />
          </td>        
        </tr>
        <tr>
          <td class="cssLabel"><asp:label ID="lblEmployeeName" runat="server" Text="Employee Name"/></td>
          <td>
            <asp:TextBox ID="txtEmployeeName" runat="server" Text='<%# Bind("Employee_Name") %>' Width="350px" class="cssTextBoxReadOnly" ReadOnly="true" />
          </td>
          <td></td> 
          <td class="cssLabel"><asp:label ID="lblEmployeeID" runat="server" Text="Employee ID"/></td>
          <td>
            <asp:TextBox ID="txtEmployeeID" runat="server" Text='<%# Bind("Employee_ID") %>' Width="350px" class="cssTextBoxReadOnly" ReadOnly="true"/>
          </td>        
        </tr>
        <tr>
          <td class="cssLabel"><asp:label ID="lblCompany" runat="server" Text="Company"/></td>
          <td>
            <asp:TextBox ID="txtCompanyName" runat="server" Width="350px" class="cssTextBoxReadOnly" ReadOnly="true"/>
          </td>
          <td></td> 
          <td class="cssLabel"><asp:label ID="lblDepartment" runat="server" Text="Department"/></td>
          <td>
            <asp:TextBox ID="txtDepartmentName" runat="server" Width="350px" class="cssTextBoxReadOnly" ReadOnly="true"/>
          </td>        
        </tr>      
        <tr>
          <td class="cssLabel"><asp:label ID="lblReportingTo" runat="server" Text="Reporting To"/></td>
          <td>
            <asp:TextBox ID="txtReportingToName" runat="server" Width="350px" class="cssTextBoxReadOnly" ReadOnly="true"/>
          </td>
          <td></td> 
          <td class="cssLabel"><asp:label ID="lblHOD" runat="server" Text="HOD"/></td>
          <td>
            <asp:TextBox ID="txtHODName" runat="server" Width="350px" class="cssTextBoxReadOnly" ReadOnly="true"/>
          </td>        
        </tr>
        <tr>
          <td class="cssLabel"><asp:label ID="lblItemRequiredDate" runat="server" Text="Item Required Date"/></td>
          <td>
            <asp:TextBox ID="txtItemRequiredDate" runat="server" Width="150px" CssClass="cssTextBox" Text='<%# Bind("ItemRequired_Date")%>'/>
            <ajaxToolkit:CalendarExtender ID="cexItemRequiredDate" runat="server" PopupButtonID="imgItemRequiredDate"
              TargetControlID="txtItemRequiredDate" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
            <asp:Image ID="imgItemRequiredDate" ImageUrl="~/images/calendar/calendar.jpg" runat="server" />
            <asp:CustomValidator ID="cfvItemRequiredDate" runat="server" ErrorMessage="Invalid date" 
              Display= "None" ControlToValidate="txtItemRequiredDate" />
            <ajaxToolkit:ValidatorCalloutExtender ID="vceItemRequiredDate" 
              runat="Server" TargetControlID="cfvItemRequiredDate" HighlightCssClass="cssTextBoxError" Width="200px" 
              WarningIconImageUrl="~/images/icons/iconwarning.gif" 
              CloseImageUrl="~/images/icons/iconclose.gif"  />
          </td>
          <td></td> 
          <td class="cssLabel"><asp:label ID="lblPurchaseFormPrintedDate" runat="server" Text="Purchase Form Printed Date"/></td>
          <td>
            <asp:TextBox ID="txtPurchaseFormPrintedDate" runat="server" Width="150px" class="cssTextBoxReadOnly" ReadOnly="true" Text='<%# Bind("PurchaseFormPrinted_Date")%>'/>
          </td>        
        </tr>
      </table>   
      <br />
      <br />
      
      <asp:UpdatePanel ID="udpItemDetails" runat="server" UpdateMode="Conditional">
        <ContentTemplate> 

          <%-- Item Details --%>
          <%-- button --%>
          <table cellpadding="0px" cellspacing="0px" style="margin-bottom:5px">
          <tr style="height:30px">
            <td style="width:100%; vertical-align:bottom">
              <asp:Label ID="lblItemDetailsEdit" runat="server" Text="Item Details" CssClass="cssScreenTitle"/>
            </td>
            <td style = "width:100px">&nbsp;</td>
            <td style="text-align:right">
              <asp:Button ID="btnAddNewItemDetailsEdit" runat="server" Text="Add Item" class="cssButton" Visible="False"/>
            </td>
            <td style="width:100px; text-align:center"></td>
          </tr>
          </table> 
  
          <UserDefined:CustomGridview id="gvwHandoverItemDetailsEdit" runat="server" 
                        DataSourceID="dtsHandoverItemDetails"
                        CellPadding="4"  
                        PagerSettings-Position="Top"                   
                        GridLines="Both" 
                        AllowPaging="True" 
                        PageSize="20"
                        DataKeyNames="Sequence" 
                        AllowSorting="True"
                        EmptyDataText="There is no item"                                           
                        AutoGenerateColumns="false"                                                                                 
                        CssClass="cssGridView" 
                        HeaderStyle-CssClass="cssGridViewHeader" 
                        RowStyle-CssClass="cssGridViewRow"
                        AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                        PagerStyle-CssClass="cssGridPager"
                        EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                        OnPreRender="gvwHandoverItemDetailsEdit_PreRender"
                        OnRowDataBound="gvwHandoverItemDetailsEdit_RowDataBound"   width="100%">            
            <Columns>
              <asp:TemplateField HeaderText="No." SortExpression="Sequence" ItemStyle-Width ="10px"  >
                <ItemTemplate >
                  <asp:Label ID="lblSequence" runat="server" Text='<%# Bind("Sequence") %>'/>
                </ItemTemplate>
              </asp:TemplateField> 
              <asp:TemplateField HeaderText="Item" SortExpression="Item_Description"    ItemStyle-Width ="150px" >
                <ItemTemplate >
                  <asp:HiddenField ID="txtItemCode" runat="server" Value='<%# Bind("Item_Code") %>'/>
                  <asp:Label ID="lblItemDescription" runat="server" Text='<%# HttpUtility.HtmlEncode(Eval("Item_Description")) %>' />
                </ItemTemplate>
              </asp:TemplateField> 
            
              
              <asp:TemplateField HeaderText="ItemRemarks" SortExpression="ItemRemark" ItemStyle-Width ="200px" >
                <ItemTemplate > 
                  <%--<asp:Label   ID="lblItemRemarks"  runat="server" Text='<%# HttpUtility.HtmlEncode(Eval("Item_remark")) %>'  />
                    <asp:TextBox ID="txtItemRemarks"  runat="server" Text='<%# Bind("Item_remark") %>' Width="200px" Height="35px" TextMode="MultiLine" class="cssTextBox" Visible='<%# InEditMode %>' ena/>
                   --%> 
                    <asp:Label   ID="lblItemRemarks"  runat="server" Text='<%# HttpUtility.HtmlEncode(Eval("Item_remark")) %>' Visible='<%# Not CBool(InEditMode) %>'/>
                  <asp:TextBox ID="txtItemRemarks"  runat="server" Text='<%# Bind("Item_remark") %>'  Height="50px" Width="95%" TextMode="MultiLine" class="cssTextBox" Visible='<%# InEditMode %>'/>
                </ItemTemplate>
              </asp:TemplateField>
              
                
              <asp:TemplateField HeaderText="Item Info"   Visible="true"  ItemStyle-Width ="180px" >
                <ItemTemplate >
                    <asp:HiddenField ID="txtItemSysNo" runat="server"  OnValueChanged="txtItemSysNoEdit_OnValueChanged"  value ='<%# Bind("Item_SysNo") %>'  /> 
                    <asp:HiddenField ID="txtEntityGroupCode" runat="server"  value ='<%# Bind("Entity_Group_Code") %>' /> 
                  <asp:HiddenField ID="txtMobilePlanSysNo" runat="server" value ='<%# Bind("MobilePlan_SysNo") %>' /> 
                  <asp:Label ID="lblItemInfo" runat="server" Text ='<%# Bind("Item_Info") %>'     />
                  <asp:HiddenField ID="hdnItemInfo" runat="server" Value='<%# Bind("Item_Info")%>'  /> 
                </ItemTemplate>
              </asp:TemplateField>
              
              
              <asp:TemplateField HeaderText="Quantity" SortExpression="Quantity"   Visible ="false" >
                <ItemTemplate >
                  <asp:Label ID="lblQuantity" runat="server" Text='<%# Bind("Quantity") %>'/>
                </ItemTemplate>
              </asp:TemplateField> 
              <asp:TemplateField HeaderText="Status" SortExpression="ItemDetail_Status_Desc"  ItemStyle-Width ="130px"  >
                <ItemTemplate >
                  <asp:Label ID="lblItemDetailStatus" runat="server" Text='<%# HttpUtility.HtmlEncode(Eval("ItemDetail_Status_Desc")) %>' Visible='<%# Not CBool(InEditMode) %>'/>
                  <asp:HiddenField ID="txtItemDetailStatus" runat="server" Value='<%# Bind("ItemDetail_Status") %>'/>
                  <asp:DropDownList ID="lstItemDetailStatus" runat="server"    class="cssDropdown" AppendDataBoundItems="true" OnSelectedIndexChanged="lstItemDetailStatus_SelectedIndexChanged" AutoPostBack="True" Visible='<%# InEditMode %>'  width="100%"  >
                    </asp:DropDownList>
                  <%-- Item Detail Status Validation
                  <asp:RequiredFieldValidator ID="rfvItemDetailStatus" runat="server" ControlToValidate="lstItemDetailStatus" ErrorMessage="Please select handover item status" Display="None" />
                  <ajaxToolkit:ValidatorCalloutExtender ID="vceRfvItemDetailStatus" runat="server" TargetControlID="rfvItemDetailStatus" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />                     
                   
                  <%-- <asp:CompareValidator id="cvItemDetailStatus" runat="server" ControlToValidate="txtItemDetailStatus" ErrorMessage="Please update status to Lost, Damaged or Returned" Operator="NotEqual"  ValueToCompare="A" Display="None"/> --%>
                  <asp:CustomValidator ID="cvItemDetailStatus" runat="server" ControlToValidate="lstItemDetailStatus" ErrorMessage="Please update status to Lost, Damaged or Returned" OnServerValidate="cvItemDetailStatus_OnServerValidate" Display= "None" />
                  <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vceCvItemDetailStatus" TargetControlID="cvItemDetailStatus" />   <br />
                  <asp:CheckBox ID="chkDispose" runat="server" Visible="false" ToolTip='<%# Bind("is_Dispose")%>' Checked ="false"  Text ="Dispose item"/>
                </ItemTemplate>
              </asp:TemplateField> 
              <asp:TemplateField HeaderText="Date" SortExpression="Status_Date"   ItemStyle-Width ="110px" >
                <ItemTemplate >
                  <asp:Label ID="lblStatusDate" runat="server" Text='<%# Bind("Status_Date", "{0:dd-MMM-yyyy}") %>' Visible='<%# Not CBool(InEditMode) %>'/>
                  <asp:TextBox ID="txtStatusDate" runat="server" Text='<%# Bind("Status_Date", "{0:dd-MMM-yyyy}") %>' class="cssTextBox" Width="80px" Visible='<%# InEditMode %>' AutoPostBack="true" OnTextChanged ="txtStatusDate_OnTextChanged"/>
                  <ajaxToolkit:CalendarExtender ID="cexStatusDate" runat="server" PopupButtonID="imgCalendarImage" TargetControlID="txtStatusDate" CssClass="cssCal" />
                  <asp:Image ID="imgCalendarImage" ImageUrl="~/images/calendar/calendar.jpg" runat="server" Visible='<%# InEditMode %>'/>
                  <%-- Status Date Validation --%>
                  <asp:RequiredFieldValidator ID="rfvStatusDate" runat="server" ControlToValidate="txtStatusDate" ErrorMessage="Please enter Date" Display="None" Enabled="False" />
                  <ajaxToolkit:ValidatorCalloutExtender ID="vceStatusDate" runat="Server" TargetControlID="rfvStatusDate" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif"  />
                  <asp:CustomValidator ID="cvStatusDate" runat="server" ControlToValidate="txtStatusDate" ErrorMessage="Invalid Date" OnServerValidate="cvStatusDate_OnServerValidate" Display= "None" ValidateEmptyText="true" />
                  <ajaxToolkit:ValidatorCalloutExtender ID="vceStatusDate2" runat="Server" TargetControlID="cvStatusDate" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif"  />
                </ItemTemplate>
              </asp:TemplateField>
              <asp:TemplateField HeaderText="StatusRemarks" SortExpression="StatusRemark"  ItemStyle-Width ="200px" >
                <ItemTemplate >
                  <asp:Label   ID="lblStatusRemarks"  runat="server" Text='<%# HttpUtility.HtmlEncode(Eval("Status_Remark")) %>' Visible='<%# Not CBool(InEditMode) %>'/>
                  <asp:TextBox ID="txtStatusRemarks"  runat="server" Text='<%# Bind("Status_Remark") %>'  Height="50px" Width="95%" TextMode="MultiLine" class="cssTextBox" Visible='<%# InEditMode %>'/>
                </ItemTemplate>
              </asp:TemplateField>
                <asp:TemplateField HeaderText="Select Asset"  ItemStyle-Width ="20px"  Visible="true" ItemStyle-HorizontalAlign ="Center" >
                <ItemTemplate >
                  <UserDefined:GridPopup ID ="gppItem"
                      Popup_URL = "popup_pages/MobilePhoneList.aspx"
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
                </ItemTemplate>
              </asp:TemplateField>
            </Columns>  
          </UserDefined:CustomGridview>
          
        </ContentTemplate>
        <Triggers>
          <asp:AsyncPostBackTrigger ControlID="btnAddNewItemDetailsEdit"  EventName="Click" />
        </Triggers>
      </asp:UpdatePanel> 
      
      <div style="text-align:right; " >
        <br> 
        
        <!-- Delete Handover Confirmation popup -->     
        <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDeleteHandoverItem" runat="server" TargetControlID="btnDeleteHandoverItem" DisplayModalPopupID="mpeDeleteHandoverItem"/>                   
        <ajaxtoolkit:ModalPopupExtender    ID="mpeDeleteHandoverItem"  runat="server" TargetControlID="btnDeleteHandoverItem" PopupControlID="pnlDeleteHandoverItem" OkControlID="btnDeleteHandoverItemOK" CancelControlID="btnDeleteHandoverItemCancel" BackgroundCssClass="cssPopupModalBackground" />

        <asp:Panel ID="pnlDeleteHandoverItem" runat="server" CssClass="cssModalPopup" Style="display: none">
          <table style="width:100%; text-align:left">
          <tr>
            <td style="width:50px"><asp:Image runat="server" ID="imgDeleteHandoverItemIcon" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
            <td><asp:Label runat="server" ID="lblDeleteHandoverItemTitle" Text="Confirmation"/></td>
          </tr>
          </table>
          .............................................................................................................................
          <br /><br />
          <center><asp:Literal runat="server" ID="litDeleteHandoverItemConfirmation" Text="Do you want to delete this record?"/></center>
          <div style="text-align: center;">
            <br><br>
            <asp:Button ID="btnDeleteHandoverItemOK"     runat="server" Text="Delete" class="cssButton" />
            <asp:Button ID="btnDeleteHandoverItemCancel" runat="server" Text="Cancel" class="cssButton" />
          </div>
        </asp:Panel>        
        
        <%-- Session Expiration: Timer Start --%>
        <asp:UpdatePanel runat="server" id="udpTimerSessionExpiration" UpdateMode="Conditional">
        <ContentTemplate>
          <asp:Timer runat="server" id="tmrSessionExpiration" OnTick="tmrSessionExpiration_onTick" Enabled="false"/>
          <UserDefined:ShowPopup ID="popShowSessionExpirationPopup" runat="server"/>
          <asp:HiddenField runat="server" ID="txtStartSessionExpiration" />
        </ContentTemplate>
        </asp:UpdatePanel>        
        <%-- Session Expiration: Timer End --%>        
                
        <%-- Session Extension: Timer Start --%>
        <asp:UpdatePanel runat="server" id="udpTimerSessionExtension" UpdateMode="Conditional">
        <ContentTemplate>
          <asp:Timer runat="server" id="tmrSessionExtension" OnTick="tmrSessionExtension_onTick" Enabled="false"/>
          <UserDefined:ShowPopup ID="popShowSessionExtensionPopup" runat="server"/>
        </ContentTemplate>
        </asp:UpdatePanel>        
        <%-- Session Extension: Timer End --%>        
      </div>

    </EditItemTemplate>
  
  </UserDefined:CustomFormView>
  
</asp:Content>



