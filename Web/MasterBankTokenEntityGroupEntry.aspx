<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="MasterBankTokenEntityGroupEntry.aspx.vb" Inherits="MasterBankTokenEntityGroupEntry" ValidateRequest="false" %>
<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup"        TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>

<asp:Content ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager runat="server" />

  <%-- main data --%>
  <asp:ObjectDataSource ID="dtsMaster" runat="server" 
    DataObjectTypeName="MasterBankTokenEntityGroup" TypeName="MasterBankTokenEntityGroupManager"
       SelectMethod="GetMasterBankTokenEntityGroup"
       InsertMethod="InsertUpdateMasterBankTokenEntityGroup" 
       UpdateMethod="InsertUpdateMasterBankTokenEntityGroup" 
       DeleteMethod="DeleteMasterBankTokenEntityGroup">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrCode"        QueryStringField="id"   Type="String" />
      <asp:Parameter            Name="rObjMessage"     Direction="InputOutput" Type="Object" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <%-- status --%>
  <asp:ObjectDataSource ID="dtsItemStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:Parameter Name="rStrSourceTable" DefaultValue="SYSMASTERSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <%-- bank --%>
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

 <asp:ObjectDataSource ID="dtsOrgStruct" runat="server" SelectMethod="GetOrgStructListWithFilter" TypeName="OrgStructManager">
          <SelectParameters>
        <asp:QueryStringParameter Name="IsEmployeeCompany" DefaultValue="false" Type="Boolean" />
        <asp:QueryStringParameter Name="IsBankTokenCompany" DefaultValue="true" Type="Boolean" />
        <asp:QueryStringParameter Name="IsLocalOperationCompany" DefaultValue="false" Type="Boolean" />
            <asp:QueryStringParameter Name="rStrBankCode" DefaultValue="" Type="String" />
       </SelectParameters>
  </asp:ObjectDataSource>
  <asp:ValidationSummary runat="server" Visible="false" />
  <UserDefined:CustomFormView ID="frmMaster" runat="server" DataSourceID="dtsMaster" style="width:100%;">

    <%-- insert item template --%>
    <InsertItemTemplate>
  
      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />   
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
       
        <div class="col-12" style="margin-bottom: 25px;">
            <div class="title2">
                <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
            </div>
        </div>

        <div class="buttons" style="margin-bottom: 7px;">

            <div class="btn-group-customize btn-group">

                <asp:Button ID="btnSave" runat="server" CommandName="Insert" Text="Save" class="cssButton" />
                <asp:Button ID="btnSaveNew" runat="server" CommandName="Insert" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
                <asp:Button ID="btnClose"   runat="server" CommandName="Cancel"  Text="Close" class="cssButton" CausesValidation="False" OnClick="btnClose_Click" />
            </div>

        </div>

 

      <table style="width:100%;"> 
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblDescription" runat="server" Text="Company Group"/></td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:TextBox ID="txtDescription" runat="server" Text='<%# Bind("Description")%>' 
            Width="300px" MaxLength="50" class="cssTextBoxMandatory" />
          <asp:RequiredFieldValidator ID="rfvDescription" runat="server" 
              ControlToValidate="txtDescription" Display="None" 
              ErrorMessage="Please enter Company Group information" InitialValue="" />
            <ajaxToolkit:ValidatorCalloutExtender ID="vceDescription" 
              runat="Server"  TargetControlID="rfvDescription" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />    
        </td>
      </tr>
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblStatus" runat="server" Text="Status"/></td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:DropDownList ID="lstStatus" runat="server" DataSourceID="dtsItemStatus" 
            DataTextField="Description" DataValueField="Code" Width="300px" 
            class="cssDropdownMandatory" ondatabound="lst_DataBound" 
            SelectedValue='<%# Bind("Status") %>'/>
         <asp:RequiredFieldValidator ID="rfvStatus" runat="server" 
            ControlToValidate="lstStatus" Display="None" 
            ErrorMessage="Please select Status information" InitialValue="" />
          <ajaxToolkit:ValidatorCalloutExtender ID="rfvStatus_ValidatorCalloutExtender" runat="Server" 
            TargetControlID="rfvStatus" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />    
        </td>            
      </tr>

      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
          <asp:Label runat="server" ID="lblDetail" style="font-weight:bold;" 
            Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.MasterBankTokenEntityGroupDetail, "Bank Group Details")%>' />
        </td>
        <td class="col-12 col-md-9">

            <asp:Button runat="server" CssClass="cssButtonSemiLong" style="margin-bottom:5px" ID="btnDetailAddNew" 
            Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonAddNewGroupDetails,"Add New Group Details") %>' 
            OnClick="btnDetailAddNew_Click" CausesValidation="false" />

          <UserDefined:CustomGridview ID="gvwDetail"   
              runat="server" 
              CellPadding="4" 
              PagerSettings-Position="Top"
              GridLines="Both" 
              AllowPaging="False" 
              PageSize="10" 
              AllowSorting="false" 
              EmptyDataText="There is no record found"
              AutoGenerateColumns="false" 
              CssClass="table table-bordered table-condensed table-hover" 
              HeaderStyle-CssClass="cssGridViewHeader"
              RowStyle-CssClass ="cssGridViewRow" 
              AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
              PagerStyle-CssClass ="cssGridPager" 
              EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow" 
              RowStyle-VerticalAlign="Top">
            <Columns> 
                     
            <asp:TemplateField HeaderText="No" SortExpression="GroupDetail_SysNo"   ControlStyle-CssClass ="display:none;">
              <ItemTemplate > 
                <asp:Label  ID="lblGroupDetailRefNo" runat="server" Text='<%# Bind("GroupDetail_SysNo")%>' /> 
            </ItemTemplate> 
            </asp:TemplateField>  
        
            <asp:TemplateField HeaderText="OrgStruct" SortExpression="OrgStruct_Desc"  >
              <ItemTemplate >
                <asp:HiddenField ID="lblOrgStructCode" runat="server" Value='<%# Bind("OrgStruct_Code")%>' />
                <asp:Label  ID="lblOrgStructDesc" runat="server" Text='<%# Bind("OrgStruct_Desc")%>' />
                <asp:DropDownList ID="lstOrgStruct"  style="width:100%;" runat="server" DataSourceID="dtsOrgStruct" DataTextField="OrgStruct_Description" DataValueField="OrgStruct_Code" class="cssDropdownMandatory" OnDataBound="lst_DataBound"   />
                <asp:RequiredFieldValidator ID="rfvOrgStruct" runat="server" ControlToValidate="lstOrgStruct" ErrorMessage="Please select Company" Display="None"/>
                <ajaxToolkit:ValidatorCalloutExtender ID="vceOrgStruct" runat="Server" TargetControlID="rfvOrgStruct" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />               
            </ItemTemplate> 
            </asp:TemplateField>  

            <asp:TemplateField HeaderText="Bank" SortExpression="Bank_Desc"  >
              <ItemTemplate >
                <asp:HiddenField ID="lblBankCode" runat="server" Value='<%# Bind("Bank_Code")%>' />
                <asp:Label  ID="lblBankDesc" runat="server" Text='<%# Bind("Bank_Desc")%>' />
                <asp:DropDownList ID="lstBank"  style="width:100%;"  runat="server" DataSourceID="dtsBank" DataTextField="Description" DataValueField="Code"   class="cssDropdownMandatory" OnDataBound="lst_DataBound"     />
                <asp:RequiredFieldValidator ID="rfvBank" runat="server" ControlToValidate="lstBank" ErrorMessage="Please select Bank" Display="None"/>
                <ajaxToolkit:ValidatorCalloutExtender ID="vceBank" runat="Server" TargetControlID="rfvBank" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />               
            </ItemTemplate> 
            </asp:TemplateField>     
                 
            <asp:TemplateField HeaderText="Bank Location" SortExpression="Location_Desc" >
              <ItemTemplate >
                <asp:HiddenField ID="lblLocationCode" runat="server" Value='<%# Bind("Location_Code")%>' />
                <asp:Label  ID="lblLocationDesc" runat="server" Text='<%# Bind("Location_Desc")%>' />
                <asp:DropDownList ID="lstLocation"  style="width:100%;" runat="server" DataSourceID="dtsLocation" DataTextField="Description" DataValueField="Code"   class="cssDropdownMandatory" OnDataBound="lst_DataBound"    />
                <asp:RequiredFieldValidator ID="rfvLocation" runat="server" ControlToValidate="lstLocation" ErrorMessage="Please select Location" Display="None"/>
                <ajaxToolkit:ValidatorCalloutExtender ID="vceLocation" runat="Server" TargetControlID="rfvLocation" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />               
            </ItemTemplate> 
            </asp:TemplateField> 
             
                
            <asp:TemplateField HeaderText="Status" SortExpression="Status_Desc" >
              <ItemTemplate >
                <asp:HiddenField ID="lblStatusCode" runat="server" Value='<%# Bind("Status_Code")%>' />
                <asp:Label  ID="lblStatusDesc" runat="server" Text='<%# Bind("Status_Desc")%>' />  
            </ItemTemplate> 
            </asp:TemplateField> 

            <asp:TemplateField HeaderText="Action" HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="60px" ItemStyle-HorizontalAlign="Center" >
              <ItemTemplate >
                <asp:LinkButton  ID="btnDeleteDetail" runat="server" Text="Delete"   CommandName="Delete" OnClick="btnDeleteDetail_Click" CausesValidation="false" Font-Underline="true" ForeColor ="Blue" />
              </ItemTemplate>
            </asp:TemplateField>  
            </Columns>
          </UserDefined:CustomGridview> 
             

        </td>        
      </tr>    
      </table>
    
    </InsertItemTemplate>
    
    <%-- edit item template --%>
    <EditItemTemplate>

        <div class="col-12" style="margin-bottom: 25px;">
            <div class="title2">
                <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
            </div>
        </div>

        <div class="buttons" style="margin-bottom: 7px;">

            <div class="btn-group-customize btn-group">

                    <asp:Button ID="btnLockMode" runat="server" Text="Edit Mode" class="cssButton" CommandArgument="View" OnClick="btnLockMode_Click" CausesValidation="false"/>
                    <asp:Button ID="btnSave" runat="server" CommandName="Update" Text="Save" class="cssButton"/>
                    <asp:Button ID="btnSaveNew" runat="server" CommandName="Update" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
                    <asp:Button ID="btnDelete" runat="server" CommandName="Delete" Text="Delete" class="cssButton" CausesValidation="false"/>      
                    <asp:Button ID="btnAddNew" runat="server" Text="Add New" class="cssButton" OnClick="btnAddNew_Click" CausesValidation="false"/>
                    <asp:Button ID="btnAudit" runat="server" Text="Audit" class="cssButton" OnClick="btnAudit_Click" CausesValidation="false" Style="display: none"/>
                    <asp:Button ID="btnPrint" runat="server" Style="display: none" Text="Print" OnClick="btnPrint_Click" class="cssButton"/>
                    <asp:Button ID="btnClose"   runat="server" CommandName="Cancel"  Text="Close" class="cssButton" CausesValidation="False" OnClick="btnClose_Click" />
            </div>

        </div>

<div class="buttons">
 
      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
      <asp:HiddenField ID="txtSectionID"   runat="server" Value='<%# Bind("Section_ID") %>'/>
      <asp:HiddenField ID="txtCode"        runat="server" Value='<%# Bind("Code") %>'/>
     
 
    </div>      
         

       
     <table style="width:100%;"> 
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblDescription" runat="server" Text="Company Group" /></td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:TextBox ID="txtDescription" runat="server" Text='<%# Bind("Description")%>' 
            Width="300px" MaxLength="50" class="cssTextBoxMandatory" />
            <asp:RequiredFieldValidator ID="rfvDescription" runat="server" 
              ControlToValidate="txtDescription" Display="None" 
              ErrorMessage="Please enter Company Group information" InitialValue="" />
            <ajaxToolkit:ValidatorCalloutExtender ID="vceDescription" runat="Server" TargetControlID="rfvDescription" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />    
        </td>
      </tr>
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblStatus" runat="server" Text="Status"/></td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:DropDownList ID="lstStatus" runat="server" DataSourceID="dtsItemStatus" 
            DataTextField="Description" DataValueField="Code" Width="300px" 
            class="cssDropdownMandatory" ondatabound="lst_DataBound" 
            SelectedValue='<%# Bind("Status") %>'/>
          <asp:RequiredFieldValidator ID="rfvStatus" runat="server" 
            ControlToValidate="lstStatus" Display="None" 
            ErrorMessage="Please select Status information" InitialValue="" />
          <ajaxToolkit:ValidatorCalloutExtender ID="rfvStatus_ValidatorCalloutExtender" runat="Server" 
            TargetControlID="rfvStatus" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />    
        </td>            
      </tr>

      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
          <asp:Label runat="server" ID="lblDetail" style="font-weight:bold" 
            Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.MasterBankTokenEntityGroupDetail, "Bank Group Details")%>' />
        </td>
         <td class="col-12 col-md-9">
          <asp:Button runat="server" CssClass="cssButtonSemiLong" style="margin-bottom:5px" ID="btnDetailAddNew" 
            Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonAddNewGroupDetails,"Add New Group Details") %>' 
            OnClick="btnDetailAddNew_Click" CausesValidation="false" />

          <UserDefined:CustomGridview ID="gvwDetail"   
              runat="server" 
              CellPadding="4" 
              PagerSettings-Position="Top"
              GridLines="Both" 
              AllowPaging="False" 
              PageSize="10" 
              AllowSorting="false" 
              EmptyDataText="There is no record found"
              AutoGenerateColumns="false" 
              CssClass="table table-bordered table-condensed table-hover" 
              HeaderStyle-CssClass="cssGridViewHeader"
              RowStyle-CssClass ="cssGridViewRow" 
              AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
              PagerStyle-CssClass ="cssGridPager" 
              EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow" 
              RowStyle-VerticalAlign="Top">
            <Columns>
                     
            <asp:TemplateField HeaderText="No" SortExpression="GroupDetail_SysNo" ControlStyle-CssClass ="display:none;">
              <ItemTemplate > 
                <asp:Label  ID="lblGroupDetailRefNo" runat="server" Text='<%# Bind("GroupDetail_SysNo")%>' /> 
            </ItemTemplate> 
            </asp:TemplateField> 
               
            <asp:TemplateField HeaderText="Company" SortExpression="OrgStruct_Desc">
              <ItemTemplate >
                <asp:HiddenField ID="lblOrgStructCode" runat="server" Value='<%# Bind("OrgStruct_Code")%>' />
                <asp:Label  ID="lblOrgStructDesc" runat="server" Text='<%# Bind("OrgStruct_Desc")%>'  Width ="250px"/>
                <asp:DropDownList ID="lstOrgStruct" runat="server" style="width:100%;" DataSourceID="dtsOrgStruct" DataTextField="OrgStruct_Description" DataValueField="OrgStruct_Code" class="cssDropdownMandatory" OnDataBound="lst_DataBound"      />
                <asp:RequiredFieldValidator ID="rfvOrgStruct" runat="server" ControlToValidate="lstOrgStruct" ErrorMessage="Please select Company" Display="None"/>
                <ajaxToolkit:ValidatorCalloutExtender ID="vceOrgStruct" runat="Server" TargetControlID="rfvOrgStruct" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />               
            </ItemTemplate> 
            </asp:TemplateField> 
                  
            <asp:TemplateField HeaderText="Bank" SortExpression="Bank_Desc" >
              <ItemTemplate >
                <asp:HiddenField ID="lblBankCode" runat="server" Value='<%# Bind("Bank_Code")%>' />
                <asp:Label  ID="lblBankDesc" runat="server" Text='<%# Bind("Bank_Desc")%>'  Width ="250px" />
                <asp:DropDownList ID="lstBank" runat="server" style="width:100%;" DataSourceID="dtsBank" DataTextField="Description" DataValueField="Code"   class="cssDropdownMandatory" OnDataBound="lst_DataBound"     />
                <asp:RequiredFieldValidator ID="rfvBank" runat="server" ControlToValidate="lstBank" ErrorMessage="Please select Bank" Display="None"/>
                <ajaxToolkit:ValidatorCalloutExtender ID="vceBank" runat="Server" TargetControlID="rfvBank" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />               
            </ItemTemplate> 
            </asp:TemplateField>     
                 
            <asp:TemplateField HeaderText="Bank Location" SortExpression="Location_Desc" >
              <ItemTemplate >
                <asp:HiddenField ID="lblLocationCode" runat="server" Value='<%# Bind("Location_Code")%>' />
                <asp:Label  ID="lblLocationDesc" runat="server" Text='<%# Bind("Location_Desc")%>'  Width ="250px"/>
                <asp:DropDownList ID="lstLocation" runat="server"  style="width:100%;" DataSourceID="dtsLocation" DataTextField="Description" DataValueField="Code"   class="cssDropdownMandatory" OnDataBound="lst_DataBound"    />
                <asp:RequiredFieldValidator ID="rfvLocation" runat="server" ControlToValidate="lstLocation" ErrorMessage="Please select Location" Display="None"/>
                <ajaxToolkit:ValidatorCalloutExtender ID="vceLocation" runat="Server" TargetControlID="rfvLocation" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />               
            </ItemTemplate> 
            </asp:TemplateField> 
                     

            <asp:TemplateField HeaderText="Status" SortExpression="Status_Desc" >
              <ItemTemplate >
                <asp:HiddenField ID="lblStatusCode" runat="server" Value='<%# Bind("Status_Code")%>' />
                <asp:Label  ID="lblStatusDesc" runat="server" Text='<%# Bind("Status_Desc")%>' />  
            </ItemTemplate> 
            </asp:TemplateField> 

            <asp:TemplateField  HeaderText="Action"  HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="60px" ItemStyle-HorizontalAlign="Center" >
              <ItemTemplate >
                <asp:LinkButton  ID="btnDeleteDetail" runat="server" Text="Delete"   CommandName="Delete" OnClick="btnDeleteDetail_Click" CausesValidation="false" Font-Underline="true" ForeColor ="Blue" />
              </ItemTemplate>
            </asp:TemplateField>  
            </Columns>
          </UserDefined:CustomGridview> 
             

        </td>        
      </tr>    
      </table>
   
        <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDelete" DisplayModalPopupID="mpeDelete"/>                   
          <ajaxtoolkit:ModalPopupExtender ID="mpeDelete"  runat="server" TargetControlID="btnDelete" PopupControlID="pnlDelete" 
            OkControlID="btnDeleteOK" CancelControlID="btnDeleteCancel" 
            BackgroundCssClass="cssPopupModalBackground" />

        <asp:Panel ID="pnlDelete" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none">

                <div class="modal-content rounded-0">
                    <div class="modal-body p-4 px-5">
                        <div class="main-content text-center">
                            <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close">
                                <span aria-hidden="true"><span class="icon-close2"></span></span>
                            </a>
                            <div class="warp-icon mb-4">
                                 <asp:Image runat="server" Height="36" ID="imgDeleteIcon" ImageUrl="~/Images/icons/Warning_Red.png" />
                            </div>
                            <div>
                                <asp:Label runat="server" ID="lblDeleteTitle" Text="Information" CssClass="modal-title" />
                                <asp:Literal runat="server" ID="litDeleteConfirmation" Text="Do you want to delete this record?" />
                                <div class="d-flex modal-btn-panel">
                                    <div class="mx-auto">
                                             <asp:Button ID="btnDeleteOK"     runat="server" Text="Delete" class="cssButton" CausesValidation="false" />
                                            <asp:Button ID="btnDeleteCancel" runat="server" Text="Cancel" class="cssButton" CausesValidation="false" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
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
  
  <script type="text/javascript">

    function ValidateEndDate(sender, args) {
      var txt1 = document.getElementById(sender.controltovalidate.replace("txtEnd","txtStart"));
      var txt2 = document.getElementById(sender.controltovalidate);
      args.IsValid = (CompareDate(txt1.value, txt2.value) < 0);
    }

  </script>
</asp:Content>
