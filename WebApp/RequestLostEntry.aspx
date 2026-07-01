<%@ Page Language="VB"  MasterPageFile="~/CommonMasterPage.master"  AutoEventWireup="false" CodeFile="RequestLostEntry.aspx.vb" Inherits="RequestLostEntry" ValidateRequest="false"%>
<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup"        TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/TextboxPopup.ascx" TagName="GridPopup" TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/RequestLostList.ascx" TagName="RequestLostList" TagPrefix="UserDefined" %>


 
<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager2" runat="server" /> 
      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />   
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
      <asp:HiddenField ID="txtRequestSysNo"   runat="server"  />
      <asp:HiddenField ID="txtItemProvider"   runat="server" Value="ALL" />
  <asp:UpdatePanel runat="server" ID="udpSelectInfo"> <ContentTemplate>   
       <%-- buttons --%>
 <div class="buttons">
  
      <asp:Label ID="lblPageTitle" runat="server" Text="Request System" CssClass="cssScreenTitle"/>
      <asp:Button ID="btnSubmitRequestLost"   runat="server"  Text="Submit"       class="cssButton" OnClick="btnSubmitRequestLost_Click"   />
      <asp:Button ID="btnCloseRequestLost"  runat="server" CommandName="Cancel" Text="Cancel"      class="cssButton" CausesValidation="False" OnClick="btnCloseRequestLost_Click" />
      
   </div>
 <br /><br /> 
      
      <table width="100%">
      
        <tr>
          <td  style="width:100px"><asp:label ID="lblEmployeeName" runat="server" Text="Employee Name" /></td>
          <td valign="top" width="300px" >

                 <asp:HiddenField ID="txtSelectedUserID" runat="server" OnValueChanged="txtSelectedUserID_OnValueChanged" Value=""/>
                 <asp:HiddenField ID="txtOrgStruct" runat="server" Value="XXX" />
                 <asp:DropDownList ID="lstEmployee" runat="server"  Width="275px" class="cssDropdownMandatory" OnTextChanged="lstEmployee_OnSelectedIndexChanged" AutoPostBack="true" OnDataBound="lst_DataBound" />
           
                <asp:TextBox ID="txtEmployeeName" runat="server" Text="" class="cssTextBoxReadOnly" ReadOnly="true" Visible="false" />
                <UserDefined:GridPopup ID ="gppUser"
                Popup_URL = "popup_pages/EmployeeList.aspx"
                Popup_WindowName = "UserWindow"
                Popup_Width = "790px"
                Popup_Height = "485px"
                Popup_Left = "100px"
                Popup_Top = "100px"
                Parameter_Value1 = "System"
                Button_CSS = "cssButtonPopUp"
                AutoPostBack = "True"    
                TargetControlID = "ctl00_cphBody_txtSelectedUserID"  
                runat = "server"              />
                <asp:RequiredFieldValidator  Enabled="true" ID="rfvUserID" runat="server" ControlToValidate="lstEmployee" ErrorMessage="Please select employee" Display="None"/>
                <ajaxToolkit:ValidatorCalloutExtender ID="vceUserID1" runat="Server" TargetControlID="rfvUserID" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />                     

          </td>
           
          <td style="width:100px"><asp:label ID="lblEmployeeID" runat="server" Text="Employee ID"  /></td>
          <td valign="top" width="300px" >
            <asp:TextBox ID="txtEmployeeID" runat="server" Text='<%# Bind("Employee_ID") %>' Width="200px" MaxLength="12" class="cssTextBoxReadOnly"  ReadOnly="true" />
          </td>        
        </tr>

        <tr>
          <td  style="width:100px"><asp:label ID="lblOrgStruct" runat="server" Text="Company" /></td>
          <td valign="top" width="300px" >
            <asp:TextBox ID="txtOrgStructDesc" runat="server" Text='' Width="300px" MaxLength="300" class="cssTextBoxReadOnly"  ReadOnly="true" />
          </td>
          <td style="width:100px"><asp:label ID="lblDepartment" runat="server" Text="Department"  /></td>
          <td valign="top" width="300px" >
            <asp:TextBox ID="txtDepartment" runat="server" Text='' Width="200px" MaxLength="200" class="cssTextBoxReadOnly"  ReadOnly="true" />
          </td>        
        </tr>

        <tr>
          <td  style="width:100px"><asp:label ID="lblReportingTo" runat="server" Text="Reporting To" /></td>
          <td valign="top" width="300px" >
            <asp:TextBox ID="txtReportingTo" runat="server" Text='' Width="300px" MaxLength="300" class="cssTextBoxReadOnly"  ReadOnly="true" />
          </td>
          <td style="width:100px"><asp:label ID="lblHOD" runat="server" Text="HOD"  /></td>
          <td valign="top" width="300px" >
            <asp:TextBox ID="txtHOD" runat="server" Text='' Width="200px" MaxLength="200" class="cssTextBoxReadOnly"  ReadOnly="true" />
          </td>        
        </tr>
       
        <tr>
          <td  style="width:100px"><asp:label ID="lblEmail" runat="server" Text="Email Account" /></td>
          <td valign="top" width="300px" >
            <asp:TextBox ID="txtEmail" runat="server" Text='' Width="300px" MaxLength="300" class="cssTextBoxReadOnly"  ReadOnly="true" />
          </td>
          <td style="width:100px"> </td>
          <td valign="top" width="300px" > 
          </td>        
        </tr>
         
      </table> 
       <br />
       <UserDefined:RequestLostList runat="server" ID="ucRequestLostList" />  
      <br />
      <br />
  
          <asp:Button runat="server" ID="btnConfirmSubmit" style="display: none" />                
          <ajaxtoolkit:ModalPopupExtender ID="mpeSubmit"  runat="server" TargetControlID="btnConfirmSubmit" PopupControlID="pnlSubmit"  
            BackgroundCssClass="cssPopupModalBackground" />

          <asp:Panel ID="pnlSubmit" runat="server" CssClass="cssModalPopup" ScrollBars="Auto" Height="300px" Width ="900px">
            <table style="width:100%; text-align:left">
            <tr>
              <td style="width:50px"><asp:Image runat="server" ID="imgSubmitIcon" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
              <td><asp:Label runat="server" ID="lblSubmitTitle" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.Confirmation, "Confirmation")%>'/></td>
            </tr>
            </table> 
              <center >
            ............................................................................................................................. 
              </center>
                  <UserDefined:CustomGridview id="gvwDataConfirmation" runat="server"  
                  CellPadding="4"   
                  PagerSettings-Position="Top"                   
                  GridLines="Both" 
                  AllowPaging="False" 
                  PageSize="10"
                  DataKeyNames="Item_code" 
                  AllowSorting="False"
                  EmptyDataText="There is no record found"                                           
                  AutoGenerateColumns="False"                                                                                 
                  CssClass="cssGridView" 
                  HeaderStyle-CssClass="cssGridViewHeader" 
                  RowStyle-CssClass="cssGridViewRow"
                  AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                  PagerStyle-CssClass="cssGridPager"
                  EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                  >            
          <Columns> 
            <asp:TemplateField HeaderText="Item" SortExpression="Item_code" ItemStyle-Width ="20%"  >
              <ItemTemplate >  
                  <asp:Label ID="lblItemDesc" runat="server" Text='<%# Bind("Item_Desc") %>' />
              </ItemTemplate>
            </asp:TemplateField> 
            <asp:TemplateField HeaderText="Details" SortExpression="Details" ItemStyle-Width ="30%" >
              <ItemTemplate >
                <asp:Label ID="lblDetails" runat="server" Text='<%# Bind("Item_Detail")%>'  />
              </ItemTemplate>
            </asp:TemplateField>  
            <asp:TemplateField HeaderText="Item Status" SortExpression="Status" ItemStyle-Width ="15%"   >
              <ItemTemplate > 
                  <asp:Label ID="lblItemStatus" runat="server" Text='<%# Bind("ItemStatus_Desc")%>'  />
               </ItemTemplate>
            </asp:TemplateField> 
            <asp:TemplateField HeaderText="Lost\Damage Date" SortExpression="Status_Date"  ItemStyle-Width ="15%"  >
              <ItemTemplate > 
                <asp:Label ID="lblStatusDate" runat="server"    Text='<%# Bind("ItemStatus_Date")%>'/> 
           </ItemTemplate>
            </asp:TemplateField> 
            <asp:TemplateField HeaderText="Remarks" SortExpression="remarks" ItemStyle-Width ="20%"  >
              <ItemTemplate >
                  <asp:Panel runat ="server"  ScrollBars ="Auto" Height ="80px" >
                        <asp:Label ID="lblRemarks" runat="server" Text='<%# Bind("ItemStatus_Remarks")%>'   />
                  </asp:Panel>
                </ItemTemplate>
            </asp:TemplateField>   
          </Columns>  
        </UserDefined:CustomGridview>
         <center >
            ............................................................................................................................. 
         </center>
              <br /> <br /> 
        <center><asp:Literal runat="server" ID="litSubmitConfirmation" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.SubmitConfirmation, "Do you want to Submit?")%>' /></center>
            <div style="text-align: center;">
              <br> 
              <asp:Button ID="btnSubmitOK"     runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonSubmit, "Submit")%>' class="cssButton" CausesValidation="false" OnClick ="btnSubmitOK_Click"/>
              <asp:Button ID="btnSubmitCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel")%>' class="cssButton" CausesValidation="false" />
            </div>
          </asp:Panel>   
 
      <asp:Button runat="server" ID="btnError" style="display: none" />                
          <ajaxtoolkit:ModalPopupExtender ID="mpeError"  runat="server" TargetControlID="btnError" PopupControlID="pnlError"  
            BackgroundCssClass="cssPopupModalBackground" /> 
          <asp:Panel ID="pnlError" runat="server" CssClass="cssModalPopup" ScrollBars="Auto" Height="200px" Width ="600px">
            <table style="width:100%; text-align:left">
            <tr>
              <td style="width:50px"><asp:Image runat="server" ID="imgError" ImageUrl="~/images/icons/iconError.gif" /></td>
              <td><asp:Label runat="server" ID="Label1" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption._Error, "Error")%>'/></td>
            </tr>
            </table> 
              <center >
            ............................................................................................................................. 
         </center> 
              <br /> <br /> 
        <center><asp:Literal runat="server" ID="litError" Text=""/></center>
            <div style="text-align: center;">
              <br> 
              <asp:Button ID="btnOK"     runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonOK, "OK")%>' class="cssButton" CausesValidation="false"  /> 
            </div>
          </asp:Panel>  
  </ContentTemplate></asp:UpdatePanel>

</asp:Content>