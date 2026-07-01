<%@ Control Language="VB" AutoEventWireup="false" CodeBehind="ItemRequestBankToken.ascx.vb" Inherits="controls_ItemRequestBankToken" %>
<%@ Register Src="~/controls/TextboxPopup.ascx" TagName="GridPopup" TagPrefix="UserDefined" %>

 <asp:ObjectDataSource ID="dtsMasterBankToken" runat="server" SelectMethod="GetBankTokenBankList" TypeName="RequestItemManager">
      <SelectParameters>
  <asp:QueryStringParameter Name="rStrOrgStructCode"   DefaultValue=""          Type="String"  />
      </SelectParameters>
  </asp:ObjectDataSource>

   <asp:ObjectDataSource ID="dtsMasterBankTokenAccessRight" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable"    DefaultValue="MASTERBANKTOKENACCESSRIGHT" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource> 

<asp:HiddenField runat="server" ID="txtRequestSysNo" />
<asp:HiddenField runat="server" ID="txtEmpID" />
<asp:HiddenField runat="server" ID="txtEmpName" />

<asp:Label       ID="lblBankTokenTitle"     runat="server" Text="Bank Token"  CssClass="cssScreenTitle" />
<asp:Button ID="btnAddNewBankToken" runat="server" Text="Add New" OnClick="btnAddNewBankToken_Click" class="cssButton" />   
<br />

<asp:UpdatePanel ID="udpBankToken" runat="server" >
    <ContentTemplate> 
      <div style="overflow:auto;width:1100px">
                   
      <UserDefined:CustomGridview id="gvwBankToken" runat="server" 
                    DataSourceID="" 
                    CellPadding="4"  
                    PagerSettings-Position="Top"                   
                    GridLines="Both" 
                    AllowPaging="False" 
                    PageSize="10"
                    DataKeyNames="Request_SysNo,BankToken_CompanyGroup_Code,BankToken_Company_Code" 
                    AllowSorting="true"
                    EmptyDataText="There is no record found"                                           
                    AutoGenerateColumns="false"                                                                                 
                    OnPageIndexChanging="gvwBankToken_PageIndexChanging"                                                              
                    CssClass="table table-bordered table-condensed table-hover" 
                    HeaderStyle-CssClass="cssGridViewHeader" 
                    RowStyle-CssClass="cssGridViewRow"
                    AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                    PagerStyle-CssClass="cssGridPager"
                    EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">            
        <Columns>
                     
          <asp:TemplateField HeaderText="" ItemStyle-Width="60px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
            <ItemTemplate >
                <asp:ImageButton ID = "btnEditBankToken"   runat="server"  ImageUrl="~/images/gridview/edit.png"  OnClick="btnEditBankToken_Click"   />
            </ItemTemplate>
          </asp:TemplateField> 
          <asp:TemplateField HeaderText="Bank" SortExpression=""  HeaderStyle-Width="100px" >
            <ItemTemplate>
                <asp:Label ID="lblSelectedBankTokenBank"         runat="server"  Text='<%# Bind("BankToken_Bank_Desc") %>'          Width="100px"  />
                <asp:HiddenField ID="txtSelectedBankTokenBank"      runat="server"  Value='<%# Bind("BankToken_Bank_Code")%>'/>
                <asp:HiddenField ID="txtSelectedBankTokenGroup"      runat="server"  Value='<%# Bind("BankToken_CompanyGroup_Code")%>'/>
                <asp:HiddenField ID="txtSelectedBankTokenCompany"      runat="server"  Value='<%# Bind("BankToken_Company_Code")%>'/>
                <asp:HiddenField ID="txtSelectedBankTokenSysNo"      runat="server"  Value='<%# Bind("BankToken_SysNo")%>'/>
                <asp:HiddenField ID="txtSelectedBankTokenStatus"      runat="server"  Value='<%# Bind("Status")%>'/>
                <asp:HiddenField ID="txtSelectedBankTokenNewToken"      runat="server"  Value='<%# Bind("BankToken_NewToken")%>'/>
                <asp:HiddenField ID="txtBankTokenRemarkOriginal"         runat="server"  value='<%# Eval("BankToken_Remark_Original")%>'   />
                <asp:HiddenField ID="txtBankAccessOriginal"      runat="server"  Value='<%# Eval("BankToken_AccessRight_Code_Original")%>'/>
            </ItemTemplate>
          </asp:TemplateField> 
          <asp:TemplateField HeaderText="Bank Location" SortExpression="" HeaderStyle-Width="100px" >
            <ItemTemplate>
                <asp:Label ID="lblSelectedBankTokenLocation"         runat="server"  Text='<%# Bind("BankToken_Bank_Location") %>'          Width="100px"  />
            </ItemTemplate>
          </asp:TemplateField> 
          <asp:TemplateField HeaderText="Company Group" SortExpression=""  HeaderStyle-Width="150px" >
            <ItemTemplate>
                <asp:Label ID="lblSelectedBankTokenCompanyGroup"         runat="server"  Text='<%# Bind("BankToken_CompanyGroup_Desc") %>'          Width="150px"  />
            </ItemTemplate>
          </asp:TemplateField> 
          <asp:TemplateField HeaderText="Company" SortExpression=""  HeaderStyle-Width="150px" >
            <ItemTemplate>
                <asp:Label ID="lblSelectedBankTokenCompany"         runat="server"  Text='<%# Bind("BankToken_Company_Desc") %>'          Width="150px"  />
            </ItemTemplate>
          </asp:TemplateField> 
          <asp:TemplateField HeaderText="Previous Access" SortExpression=""  HeaderStyle-Width="100px" >
            <ItemTemplate>
                <asp:Label ID="lblSelectedBankTokenAccessOriginal"         runat="server"  Text='<%# Bind("BankToken_AccessRight_Desc_Original") %>'          Width="100px"  />
            </ItemTemplate>
          </asp:TemplateField>
          <asp:TemplateField HeaderText="New Access" SortExpression=""  HeaderStyle-Width="100px" >
            <ItemTemplate>
                <asp:Label ID="lblSelectedBankTokenAccess"         runat="server"  Text='<%# Bind("BankToken_AccessRight_Desc") %>'          Width="100px"  />
            </ItemTemplate>
          </asp:TemplateField> 
          <asp:TemplateField HeaderText="Remark" SortExpression=""  HeaderStyle-Width="170px" >
            <ItemTemplate>
                <asp:Label ID="lblSelectedBankTokenRemark"         runat="server"  Text='<%# Bind("BankToken_Remark")%>'          Width="170px"  />
            </ItemTemplate>
          </asp:TemplateField> 
          <asp:TemplateField HeaderText="Request Action" SortExpression=""  HeaderStyle-Width="80px" >
            <ItemTemplate>
                <asp:Label ID="lblSelectedBankTokenRequestAction"         runat="server"  Text='<%# Bind("BankToken_Status_Desc") %>'          Width="80px"  />
            </ItemTemplate>
          </asp:TemplateField> 
        </Columns>  
      </UserDefined:CustomGridview>
                 
                  
    </div>
           
    <asp:Panel ID="pnlEditBankToken" runat="server" Visible = "false" >
                     
        <table>
        <tr>
          <td class="cssLabel"><asp:label ID="lblSelectBank" runat="server" Text="Bank" Width="200px"/></td>
          <td width="350px">
            <asp:DropDownList ID="lstBank" runat="server" DataSourceID="dtsMasterBankToken" DataTextField="Description" DataValueField="Code" Width="300px" class="cssDropdownMandatory" OnDataBound="lstBank_DataBound" OnSelectedIndexChanged="lstBank_SelectedIndexChanged" AutoPostBack="true"  InitialValue="xxx"/>
              <asp:RequiredFieldValidator ID="rfvBank" runat="server" ControlToValidate="lstBank" ErrorMessage="Please select Bank" Display="none" ValidationGroup="EditBankToken"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceBank" runat="Server" TargetControlID="rfvBank" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
                    <asp:HiddenField ID="txtBankTokenNewToken"      runat="server"  />
             <asp:HiddenField ID="txtBankTokenSysNo"      runat="server"  />
          </td>
          <td></td>
        </tr>
          <tr>
          <td class="cssLabel"><asp:label ID="lblCompanyGroup" runat="server" Text="Company Group" /></td>
          <td colspan="2">
            <asp:DropDownList ID="lstCompanyGroup" runat="server"  Width="300px" class="cssDropdownMandatory" OnDataBound="lstCompanyGroup_DataBound" OnSelectedIndexChanged="lstCompanyGroup_SelectedIndexChanged" AutoPostBack="true"/>
            <UserDefined:GridPopup ID ="gppCheckGroup"
              Popup_URL = "popup_pages/BankTokenGroupList.aspx"
              Popup_WindowName = "UserWindow"
              Popup_Width = "800px"
              Popup_Height = "520px"
              Popup_Left = "100px"
              Popup_Top = "100px"
              Parameter_Value1 = ""
              Button_CSS = "cssButtonMid" 
              AutoPostBack = "True"    
              TargetControlID =  ""
              Button_Text ="Check Group"
              runat = "server" />
              <asp:RequiredFieldValidator ID="rfvCompanyGroup" runat="server" ControlToValidate="lstCompanyGroup" ErrorMessage="Please select Bank" Display="none" ValidationGroup="EditBankToken"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceCompanyGroup" runat="Server" TargetControlID="rfvBank" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
            
            </td>
      
                       
          </tr>
          <tr>
            <td colspan="3">
              <UserDefined:CustomGridview id="gvwBankTokenCompanyList" runat="server" 
                    Width="1100px"
                    DataSourceID="" 
                    CellPadding="4"  
                    PagerSettings-Position="Top"                   
                    GridLines="Both" 
                    AllowPaging="False" 
                    PageSize="10"
                    DataKeyNames="EntityGroup_Code,Entity_Code" 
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
          <asp:TemplateField HeaderText="Company" SortExpression="" ItemStyle-Width ="400px" HeaderStyle-Width="400px" >
            <ItemTemplate>
                <asp:Label ID="lblBankTokenCompanyDesc"         runat="server"  Text='<%# Bind("Description") %>'          Width="400px"  />
                <asp:HiddenField ID="txtBankTokenCompanyCode"      runat="server"  Value='<%# Bind("Entity_Code")%>'/>
                <asp:HiddenField ID="txtBankTokenStatusCode"      runat="server"  Value='<%# Bind("Status_Code")%>'/>
               
            </ItemTemplate>
          </asp:TemplateField> 
            <asp:TemplateField HeaderText="Access" SortExpression="" ItemStyle-Width ="180px" HeaderStyle-Width="180px" >
            <ItemTemplate>
                <asp:DropDownList ID="lstBankAccess" runat="server"  DataSourceID="dtsMasterBankTokenAccessRight"  DataTextField="Description" DataValueField="Code" Width="180px" class="cssDropdownMandatory" OnDataBound="lstBankTokenAccessRight_DataBound"  OnSelectedIndexChanged="lstBankTokenAccessRight_SelectedIndexChanged" AutoPostBack="true"  />
                <asp:HiddenField ID="txtBankAccessOriginal"      runat="server"  Value='<%# Eval("AccessRight_Code")%>'/>
              <asp:HiddenField ID="txtBankAccessOriginalDesc"      runat="server"  />
                  
              <asp:RequiredFieldValidator ID="rfvBankAccess" runat="server" ControlToValidate="lstBankAccess" ErrorMessage="Please select Bank Token Access Right" Display="None" ValidationGroup="EditBankToken" Enabled="false"/>
                <ajaxToolkit:ValidatorCalloutExtender ID="vceBankAccess" runat="Server" TargetControlID="rfvBankAccess" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                     
            </ItemTemplate>
          </asp:TemplateField> 
            <asp:TemplateField HeaderText="Remark" SortExpression="" ItemStyle-Width ="400px" HeaderStyle-Width ="400px">
            <ItemTemplate>
                <asp:TextBox ID="txtBankTokenRemark"         runat="server"  Text='<%# Bind("Remark") %>'          Width="400px"  />
                <asp:HiddenField ID="txtBankTokenRemarkOriginal"         runat="server"  value='<%# Eval("Remark") %>'   />
            </ItemTemplate>
          </asp:TemplateField> 
          <asp:TemplateField HeaderText="Assign" SortExpression="" ItemStyle-Width ="100px" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" >
            <ItemTemplate>
                <asp:CheckBox runat="server" ID="chkAssigned" />
                <asp:CheckBox runat="server" ID="chkAssignedOriginal" Visible="false"  />
            </ItemTemplate>
          </asp:TemplateField> 
                  
        </Columns>  
      </UserDefined:CustomGridview>

            </td>
          </tr>
          <tr>
            <td></td>
            <td></td>
                        
            <td align="right" >
              <asp:Button ID="btnCancelBankToken" runat="server" Text="Cancel" class="cssButton" OnClick="btnCancelBankToken_Click" CausesValidation="false"  /> 
              <asp:Button ID="btnAddBankToken" runat="server" Text="Save" class="cssButton" OnClick="btnAddBankToken_Click" ValidationGroup="EditBankToken" />
                           

            </td>
          </tr> 
        </table>

        <asp:Button runat="server" ID="btnConfirmSetBankToken" style="display: none" />
        <ajaxtoolkit:ModalPopupExtender    ID="mpeConfirmSetBankToken"  runat="server" TargetControlID="btnConfirmSetBankToken" PopupControlID="pnlConfirmSetBankToken" CancelControlID="btnConfirmSetBankTokenCancel" BackgroundCssClass="cssPopupModalBackground" />
      
        <asp:Panel ID="pnlConfirmSetBankToken" runat="server" CssClass="cssModalPopup" Style="display: none" ScrollBars="Auto">
          <table style="width:100%; text-align:left">
          <tr>
            <td style="width:50px"><asp:Image runat="server" ID="imgConfirmSetBankToken" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
            <td><asp:Label runat="server" ID="lblConfirmSetBankTokenTitle" Text="Information"/></td>
          </tr>
          </table>
          .............................................................................................................................
          <br />

          <center><asp:Literal runat="server" ID="litConfirmSetBankToken" Text="This action will add/revoke/update bank token access"/></center>
              <div style="text-align: center;">
                <br><br>

                <asp:Button ID="btnConfirmSetBankTokenOK" runat="server" Text="OK" class="cssButton" OnClick="btnConfirmSetBankTokenOK_Click" />
                <asp:Button ID="btnConfirmSetBankTokenCancel" runat="server" Text="Cancel" class="cssButton" />
              </div>
        
          <br />
        </asp:Panel>    

        <asp:Button runat="server" ID="btnErrorSelectAccessRight" style="display: none" />
        <ajaxtoolkit:ModalPopupExtender    ID="mpeErrorSelectAccessRight"  runat="server" TargetControlID="btnErrorSelectAccessRight" PopupControlID="pnlErrorSelectAccessRight" CancelControlID="btnErrorSelectAccessRightCancel" BackgroundCssClass="cssPopupModalBackground" />
      
        <asp:Panel ID="pnlErrorSelectAccessRight" runat="server" CssClass="cssModalPopup" Style="display: none">
          <table style="width:100%; text-align:left">
          <tr>
            <td style="width:50px"><asp:Image runat="server" ID="imgErrorSeletAccessRight" ImageUrl="~/images/icons/iconError.gif" /></td>
            <td><asp:Label runat="server" ID="lblErrorSelectAccessRightTitle" Text="Error"/></td>
          </tr>
          </table>
          .............................................................................................................................
          <br /><br />
          <center><asp:Literal runat="server" ID="litErrorSelectAccesRight" Text="Please select access right"/></center>
              <div style="text-align: center;">
                <br><br>
                <asp:Button ID="btnErrorSelectAccessRightCancel" runat="server" Text="OK" class="cssButton" />
              </div>
        
          <br />
        </asp:Panel>    

        <asp:Button runat="server" ID="btnErrorExistingToken" style="display: none" />
        <ajaxtoolkit:ModalPopupExtender    ID="mpeErrorExistingToken"  runat="server" TargetControlID="btnErrorExistingToken" PopupControlID="pnlErrorExistingToken" CancelControlID="btnErrorExistingTokenCancel" BackgroundCssClass="cssPopupModalBackground" />
      
        <asp:Panel ID="pnlErrorExistingToken" runat="server" CssClass="cssModalPopup" Style="display: none">
          <table style="width:100%; text-align:left">
          <tr>
            <td style="width:50px"><asp:Image runat="server" ID="Image1" ImageUrl="~/images/icons/iconError.gif" /></td>
            <td><asp:Label runat="server" ID="lblErrorExistingTokenTitle" Text="Error"/></td>
          </tr>
          </table>
          .............................................................................................................................
          <br /><br />
          <center><asp:Literal runat="server" ID="litErrorExistingToken" Text="This bank token has been assigned to the employee."/></center>
              <div style="text-align: center;">
                <br><br>
                <asp:Button ID="btnErrorExistingTokenCancel" runat="server" Text="OK" class="cssButton" />
              </div>
        
          <br />
        </asp:Panel>    
      
      


    </asp:Panel>


                      
                    
      
    </ContentTemplate>

    </asp:UpdatePanel>