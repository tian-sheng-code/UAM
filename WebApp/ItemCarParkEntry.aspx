<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeFile="ItemCarParkEntry.aspx.vb" Inherits="ItemCarParkEntry" ValidateRequest="false" %>
<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup"        TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/HandoverList.ascx" TagName="HandoverList" TagPrefix="UserDefined" %>


<asp:Content ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager runat="server" />

  <%-- main data --%>
  <asp:ObjectDataSource ID="dtsMaster" runat="server" 
    DataObjectTypeName="ItemCarPark" TypeName="ItemCarParkManager"
       SelectMethod="GetItemCarPark"
       InsertMethod="InsertUpdateItemCarPark" 
       UpdateMethod="InsertUpdateItemCarPark" 
       DeleteMethod="DeleteItemCarPark">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrCode"        QueryStringField="id"   Type="String" />
      <asp:Parameter            Name="rObjMessage"     Direction="InputOutput" Type="Object" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <%-- status --%>
  <asp:ObjectDataSource ID="dtsItemStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:Parameter Name="rStrSourceTable" DefaultValue="SYSITEMCARPARKHEADSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <%-- company --%>
  <asp:ObjectDataSource ID="dtsOrgStruct" runat="server" SelectMethod="GetOrgStructList" TypeName="OrgStructManager">
  </asp:ObjectDataSource>

  <UserDefined:CustomFormView ID="frmMaster" runat="server" DataSourceID="dtsMaster">

    <%-- insert item template --%>
    <InsertItemTemplate>
    
      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />   
      <asp:HiddenField ID="txtSaveNew"     runat="server" />

  <%-- buttons --%>
     <div class="buttons">
      
        <asp:Label ID="lblPageTitle" runat="server" Text="Item Car Park Information Entry Screen" CssClass="cssScreenTitle"/> 
        <asp:Button ID="btnSave" runat="server" CommandName="Insert" Text="Save" class="cssButton" />
        <asp:Button ID="btnSaveNew" runat="server" CommandName="Insert" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
        <asp:Button ID="btnClose"   runat="server" CommandName="Cancel"  Text="Close" class="cssButton" CausesValidation="False" OnClick="btnClose_Click" />
           
    </div> <br /><br />    

      <table>
      <tr>
        <td class="cssLabel"><asp:label width="250px" ID="lblItem" runat="server" 
            Text="Item"/></td>
        <td>
          <asp:TextBox ID="txtItem" runat="server" Text='Car Park' Width="200px" class="cssTextBoxReadOnly" ReadOnly="true" />
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblCode" runat="server" Text="Code"/></td>
        <td>
          <asp:TextBox ID="txtCode" runat="server" Text='<%# Bind("Item_Code") %>' 
            Width="200px" MaxLength="12" CssClass="cssTextBoxMandatory" />
          <%-- Code Validation --%>
          <asp:RequiredFieldValidator ID="rfvCode" runat="server" ControlToValidate="txtCode" ErrorMessage="Please enter Code information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceCode1" runat="Server" TargetControlID="rfvCode" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />                     
          <asp:RegularExpressionValidator runat="server" ID="revCode" ControlToValidate="txtCode" ErrorMessage="Please enter the following range of characters a-z, A-Z, 0-9 and spacing is not allowed" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceCode2" runat="Server" TargetControlID="revCode" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />                     
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblCarPlateNo" runat="server" Text="Car Plate#"/></td>
        <td>
          <asp:TextBox ID="txtCarPlateNo" runat="server" Text='<%# Bind("CarPlate_No") %>' 
            Width="200px" MaxLength="30" class="cssTextBox" 
            CssClass="cssTextBox" />
          &nbsp;<asp:RequiredFieldValidator ID="rfvCarPlateNo" runat="server" 
            ControlToValidate="txtCarPlateNo" Display="None" 
            ErrorMessage="Please enter Car Plate# information" InitialValue="" Enabled ="false" />
          <ajaxToolkit:ValidatorCalloutExtender ID="rfvCarPlateNo_ValidatorCalloutExtender" 
            runat="Server" CloseImageUrl="~/images/icons/iconclose.gif" 
            HighlightCssClass="cssTextBoxError" TargetControlID="rfvCarPlateNo" 
            WarningIconImageUrl="~/images/icons/iconwarning.gif" Width="200px" />
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblIUCode" runat="server" Text="IU#"/></td>
        <td>
          <asp:TextBox ID="txtIUCode" runat="server" Text='<%# Bind("IU_Code") %>' 
            Width="200px" MaxLength="50" class="cssTextBox" />
          &nbsp;<asp:RequiredFieldValidator ID="rfvIUCode" runat="server" 
              ControlToValidate="txtIUCode" Display="None" 
              ErrorMessage="Please enter IU# information" InitialValue=""  Enabled ="false" />
            <ajaxToolkit:ValidatorCalloutExtender ID="rfvIUCode_ValidatorCalloutExtender" 
              runat="Server" CloseImageUrl="~/images/icons/iconclose.gif" 
              HighlightCssClass="cssTextBoxError" TargetControlID="rfvIUCode" 
              WarningIconImageUrl="~/images/icons/iconwarning.gif" Width="200px" />
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblStart" runat="server" Text="Start Date"/></td>
        <td>
          <asp:TextBox ID="txtStart" runat="server" Text='<%# Bind("PeriodStart_Date") %>' 
            Width="100px" MaxLength="11" class="cssTextBoxMandatory" />
          <ajaxToolkit:CalendarExtender ID="cexStart" runat="server" PopupButtonID="imgStart"
            TargetControlID="txtStart" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
          <asp:Image ID="imgStart" ImageUrl="~/images/calendar/calendar.jpg" runat="server" />
          <asp:RequiredFieldValidator ID="rfvStart" runat="server" 
              ControlToValidate="txtStart" Display="None" 
              ErrorMessage="Please enter Start Date information" InitialValue="" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceStart" 
            runat="Server" CloseImageUrl="~/images/icons/iconclose.gif" 
            HighlightCssClass="cssTextBoxError" TargetControlID="rfvStart" 
            WarningIconImageUrl="~/images/icons/iconwarning.gif" Width="200px" />
          <asp:CustomValidator ID="cfvStart" runat="server" ErrorMessage="Invalid date" 
            ClientValidationFunction="ValidateDate" Display= "None" ControlToValidate="txtStart" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceStart2" 
            runat="Server" TargetControlID="cfvStart" HighlightCssClass="cssTextBoxError" Width="200px" 
            WarningIconImageUrl="~/images/icons/iconwarning.gif" 
            CloseImageUrl="~/images/icons/iconclose.gif"  />
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblEnd" runat="server" Text="End Date"/></td>
        <td>
          <asp:TextBox ID="txtEnd" runat="server" Text='<%# Bind("PeriodEnd_Date") %>' 
            Width="100px" MaxLength="11" class="cssTextBox" />
          <ajaxToolkit:CalendarExtender ID="cexEnd" runat="server" PopupButtonID="imgEnd"
            TargetControlID="txtEnd" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
          <asp:Image ID="imgEnd" ImageUrl="~/images/calendar/calendar.jpg" runat="server" />
          <asp:CustomValidator ID="cfvEnd" runat="server" ErrorMessage="Invalid date" 
            ClientValidationFunction="ValidateDate" Display= "None" ControlToValidate="txtEnd" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceEnd" 
            runat="Server" TargetControlID="cfvEnd" HighlightCssClass="cssTextBoxError" Width="200px" 
            WarningIconImageUrl="~/images/icons/iconwarning.gif" 
            CloseImageUrl="~/images/icons/iconclose.gif"  />
          <asp:CustomValidator ID="cfvEnd2" runat="server" ErrorMessage="End date must be greated than start date." 
            ClientValidationFunction="ValidateEndDate" Display= "None" ControlToValidate="txtEnd" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceEnd2" 
            runat="Server" TargetControlID="cfvEnd2" HighlightCssClass="cssTextBoxError" Width="200px" 
            WarningIconImageUrl="~/images/icons/iconwarning.gif" 
            CloseImageUrl="~/images/icons/iconclose.gif"  />
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblCompany" runat="server" Text="Company"/></td>
        <td>
          <asp:DropDownList ID="lstCompany" 
            runat="server" class="cssDropdown" 
            DataSourceID="dtsOrgStruct" DataTextField="Short_Name" 
            DataValueField="OrgStruct_Code" ondatabound="lst_DataBound" 
            SelectedValue='<%# Bind("OwnedCompany_Code") %>' Width="200px" />
          &nbsp;<asp:RequiredFieldValidator ID="rfvCompany" runat="server" 
            ControlToValidate="lstCompany" Display="None" 
            ErrorMessage="Please select Company information" InitialValue="" Enabled ="false"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="rfvCompany_ValidatorCalloutExtender" 
            runat="Server" CloseImageUrl="~/images/icons/iconclose.gif" 
            HighlightCssClass="cssTextBoxError" TargetControlID="rfvCompany" 
            WarningIconImageUrl="~/images/icons/iconwarning.gif" Width="200px" />
        </td>
      </tr>             
      <tr>
        <td class="cssLabel"><asp:label ID="lblStatus" runat="server" Text="Status"/></td>
        <td>
          <asp:DropDownList ID="lstStatus" runat="server" DataSourceID="dtsItemStatus" 
            DataTextField="Description" DataValueField="Code" Width="200px" 
            class="cssDropdownMandatory" ondatabound="lst_DataBound" 
            SelectedValue='<%# Bind("Status") %>'/>
          &nbsp;<asp:RequiredFieldValidator ID="rfvStatus" runat="server" 
            ControlToValidate="lstStatus" Display="None" 
            ErrorMessage="Please select Status information" InitialValue="" />
          <ajaxToolkit:ValidatorCalloutExtender ID="rfvStatus_ValidatorCalloutExtender" runat="Server" 
            TargetControlID="rfvStatus" HighlightCssClass="cssTextBoxError" Width="200px" 
            WarningIconImageUrl="~/images/icons/iconwarning.gif" 
            CloseImageUrl="~/images/icons/iconclose.gif" />
        </td>            
      </tr>
      </tr>
        <tr>
          <td class="cssLabel">
            <asp:Label ID="lblRemark" runat="server" Text="Remark" />
          </td>
          <td>
            <asp:TextBox ID="txtRemark" runat="server" class="cssTextBox" 
              MaxLength="2000" Text='<%# Bind("Remark") %>' 
              Width="400px" Height="100px" Rows="4" TextMode="MultiLine" />
            <asp:RegularExpressionValidator ID="revRemark" runat="server" 
              ErrorMessage="Please enter text not more than 2000 characters." 
              Display= "None" ControlToValidate="txtRemark" ValidationExpression="^[\s\S]{0,2000}$" />
            <ajaxToolkit:ValidatorCalloutExtender ID="vceRemark" runat="Server" 
              TargetControlID="revRemark" HighlightCssClass="cssTextBoxError" 
              Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" 
              CloseImageUrl="~/images/icons/iconclose.gif"  />            
          </td>
        </tr>
      </table>

      <%-- Item Car Park Detail --%>
      <table width="80%">
      <tr>
        <td>
          <asp:Label runat="server" ID="lblDetail" style="font-weight:bold" 
            Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ItemCarParkDetail,"Temporary Car") %>' />
        </td>
        <td align="right">
          <asp:Button runat="server" CssClass="cssButtonLong" style="margin-bottom:5px" ID="btnDetailAddNew" 
            Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonAddNew & Resources.Caption.ItemCarParkDetail, "Add New Temporary Car")%>' 
            OnClick="btnDetailAddNew_Click" CausesValidation="false" />
        </td>
      </tr>
      <tr>
        <td colspan="2">
          <UserDefined:CustomGridview ID="gvwDetail" runat="server" CellPadding="4" PagerSettings-Position="Top"
            GridLines="Both" AllowPaging="False" PageSize="10" AllowSorting="false" EmptyDataText='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.GridNoRecord, "There is no record found")%>'
            AutoGenerateColumns="false" CssClass="cssGridView" HeaderStyle-CssClass="cssGridViewHeader"
            RowStyle-CssClass="cssGridViewRow" AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
            PagerStyle-CssClass="cssGridPager" EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
            OnRowDataBound="gvwDetail_RowDataBound" RowStyle-VerticalAlign="Top">
            <Columns>
              <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="80" ItemStyle-Wrap="false">
                <HeaderTemplate>
                  <%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ItemCarParkDetailPeriodStartDate, "Start")%></HeaderTemplate>
                <ItemTemplate>
                  <%# Eval("PeriodStart_Date") %></ItemTemplate>
                <EditItemTemplate>
                  <asp:TextBox Width="80px" runat="server" ID="txtStart" Text='<%# Eval("PeriodStart_Date") %>'
                    CssClass="cssTextBoxMandatory" />
                  <ajaxToolkit:CalendarExtender ID="cexStart" runat="server" PopupButtonID="imgStart"
                    TargetControlID="txtStart" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
                  <asp:Image ID="imgStart" ImageUrl="~/images/calendar/calendar.jpg" runat="server" />
                  <asp:RequiredFieldValidator ValidationGroup="detail" ID="rfvStart" runat="server"
                    ControlToValidate="txtStart" 
                    ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.ItemCarParkDetailPeriodStartDateRequired,"Please enter Start information") %>'
                    Display="None" />
                  <ajaxToolkit:ValidatorCalloutExtender ID="vceRfvStart" runat="Server" TargetControlID="rfvStart"
                    HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif"
                    CloseImageUrl="~/images/icons/iconclose.gif" />
                  <asp:CustomValidator ID="cvStart" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.ItemCarParkDetailInvalidDate,"Invalid date") %>'
                    ClientValidationFunction="ValidateDate" Display="None" ControlToValidate="txtStart"
                    ValidationGroup="detail" />
                  <ajaxToolkit:ValidatorCalloutExtender ID="vceStart" runat="Server" TargetControlID="cvStart"
                    HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif"
                    CloseImageUrl="~/images/icons/iconclose.gif" />
                </EditItemTemplate>
              </asp:TemplateField>
              <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="80" ItemStyle-Wrap="false">
                <HeaderTemplate>
                  <%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ItemCarParkDetailPeriodEndDate, "End")%></HeaderTemplate>
                <ItemTemplate>
                  <%# Eval("PeriodEnd_Date") %></ItemTemplate>
                <EditItemTemplate>
                  <asp:TextBox Width="80px" runat="server" ID="txtEnd" Text='<%# Eval("PeriodEnd_Date") %>'
                    CssClass="cssTextBox" />
                  <ajaxToolkit:CalendarExtender ID="cexEnd" runat="server" PopupButtonID="imgEnd" TargetControlID="txtEnd"
                    CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
                  <asp:Image ID="imgEnd" ImageUrl="~/images/calendar/calendar.jpg" runat="server" />
                  <asp:CustomValidator ID="cvEnd" runat="server" 
                    ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.ItemCarParkDetailInvalidDate,"Invalid date") %>'
                    ClientValidationFunction="ValidateDate" Display="None" ControlToValidate="txtEnd"
                    ValidationGroup="detail" />
                  <ajaxToolkit:ValidatorCalloutExtender ID="vceEnd" runat="Server" TargetControlID="cvEnd"
                    HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif"
                    CloseImageUrl="~/images/icons/iconclose.gif" />
                  <asp:CustomValidator ID="cvEnd2" runat="server" 
                    ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.ItemCarParkDetailInvalidPeriodEndDate,"End date must be greater than Start date") %>'
                    ClientValidationFunction="ValidateEndDate" Display="None" ControlToValidate="txtEnd"
                    ValidationGroup="detail" />
                  <ajaxToolkit:ValidatorCalloutExtender ID="vceEnd2" runat="Server" TargetControlID="cvEnd2"
                    HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif"
                    CloseImageUrl="~/images/icons/iconclose.gif" />
                </EditItemTemplate>
              </asp:TemplateField>
              <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="100">
                <HeaderTemplate>
                  <%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ItemCarParkDetailCarPlateNo, "Car Plate#")%></HeaderTemplate>
                <ItemTemplate><%#HttpUtility.HtmlEncode(Eval("CarPlate_No"))%></ItemTemplate>
                <EditItemTemplate>
                  <asp:TextBox runat="server" MaxLength="30" Width="100px" ID="txtCarPlateNo"
                    Text='<%# Eval("CarPlate_No") %>' CssClass="cssTextBoxMandatory" />
                  <asp:RequiredFieldValidator ValidationGroup="detail" ID="rfvCarPlateNo" runat="server"
                    ControlToValidate="txtCarPlateNo" 
                    ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.ItemCarParkDetailCarPlateNoRequired,"Please enter Car Plate# information") %>'
                    Display="None" />
                  <ajaxToolkit:ValidatorCalloutExtender ID="vceCarPlateNo" runat="Server" TargetControlID="rfvCarPlateNo"
                    HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif"
                    CloseImageUrl="~/images/icons/iconclose.gif" />
                </EditItemTemplate>
              </asp:TemplateField>
              <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="130">
                <HeaderTemplate>
                  <%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ItemCarParkDetailIUCode, "IU#")%></HeaderTemplate>
                <ItemTemplate><%#HttpUtility.HtmlEncode(Eval("IU_Code"))%></ItemTemplate>
                <EditItemTemplate>
                  <asp:TextBox runat="server" MaxLength="50" Width="130px" ID="txtIUCode"
                    Text='<%# Eval("IU_Code") %>' CssClass="cssTextBoxMandatory" />
                  <asp:RequiredFieldValidator ValidationGroup="detail" ID="rfvIUCode" runat="server"
                    ControlToValidate="txtIUCode" 
                    ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.ItemCarParkDetailIUCodeRequired,"Please enter IU# information") %>'
                    Display="None" />
                  <ajaxToolkit:ValidatorCalloutExtender ID="vceIUCode" runat="Server" TargetControlID="rfvIUCode"
                    HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif"
                    CloseImageUrl="~/images/icons/iconclose.gif" />
                </EditItemTemplate>
              </asp:TemplateField>
              <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="170">
                <HeaderTemplate>
                  <%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ItemCarParkDetailRemark, "Remark")%></HeaderTemplate>
                <ItemTemplate>
                  <pre style="width: 170px; min-height: 20px; max-height: 50px; margin: 0; padding: 0; overflow: auto;"><%#HttpUtility.HtmlEncode(Eval("Remark"))%></pre>
                </ItemTemplate>
                <EditItemTemplate>
                  <asp:TextBox MaxLength="2000" Width="170px" Height="50px" runat="server" ID="txtRemark"
                    TextMode="MultiLine" Text='<%# Eval("Remark") %>' CssClass="cssTextBox" />
                  <asp:RegularExpressionValidator ID="revRemark" runat="server" 
                    ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.ItemCarParkDetailRemarkMaxChars, "Please enter text not more than 2000 characters.")%>'
                    Display="None" ControlToValidate="txtRemark" ValidationExpression="^[\s\S]{0,2000}$"
                    ValidationGroup="detail" />
                  <ajaxToolkit:ValidatorCalloutExtender ID="vceRemark" runat="Server" TargetControlID="revRemark"
                    HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif"
                    CloseImageUrl="~/images/icons/iconclose.gif" />
                </EditItemTemplate>
              </asp:TemplateField>
              <asp:TemplateField ItemStyle-Width="10" ItemStyle-Wrap="false">
                <ItemTemplate>
                  <asp:Button runat="server" CssClass="cssButton" ID="btnEdit" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonEdit,"Edit") %>'
                    OnClick="btnDetailEdit_Click" CausesValidation="false" />
                  <asp:Button runat="server" CssClass="cssButton" ID="btnDelete" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonDelete,"Delete") %>'
                    OnClick="btnDetailDelete_Click" CausesValidation="false" />
                  <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDelete"
                    DisplayModalPopupID="mpeDelete" />
                  <ajaxToolkit:ModalPopupExtender ID="mpeDelete" runat="server" TargetControlID="btnDelete"
                    PopupControlID="pnlDelete" OkControlID="btnDeleteOK" CancelControlID="btnDeleteCancel"
                    BackgroundCssClass="cssPopupModalBackground" />
                  <asp:Panel ID="pnlDelete" runat="server" CssClass="cssModalPopup" Style="display: none">
                    <table style="width: 100%; text-align: left">
                      <tr>
                        <td style="width: 50px">
                          <asp:Image runat="server" ID="imgDeleteIcon" ImageUrl="~/images/icons/iconConfirmation.gif" />
                        </td>
                        <td>
                          <asp:Label runat="server" ID="lblDeleteTitle" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.Confirmation,"Confirmation") %>' />
                        </td>
                      </tr>
                    </table>
                    .............................................................................................................................
                    <br />
                    <br />
                    <center>
                      <asp:Literal runat="server" ID="litDeleteConfirmation" Text="Do you want to delete this record?" /></center>
                    <div style="text-align: center;">
                      <br>
                      <br>
                      <asp:Button ID="btnDeleteOK" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonOK,"OK") %>'
                        class="cssButton" CausesValidation="false" />
                      <asp:Button ID="btnDeleteCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonCancel,"Cancel") %>'
                        class="cssButton" CausesValidation="false" />
                    </div>
                  </asp:Panel>
                </ItemTemplate>
                <EditItemTemplate>
                  <asp:Button runat="server" CssClass="cssButton" ID="btnAdd" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonAdd,"Add") %>'
                    OnClick="btnDetailAdd_Click" ValidationGroup="detail" />
                  <asp:Button runat="server" CssClass="cssButton" ID="btnUpdate" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonUpdate,"Update") %>'
                    OnClick="btnDetailUpdate_Click" ValidationGroup="detail" />
                  <asp:Button runat="server" CssClass="cssButton" ID="btnCancel" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonCancel,"Cancel") %>'
                    OnClick="btnDetailCancel_Click" CausesValidation="false" />
                </EditItemTemplate>
              </asp:TemplateField>
            </Columns>
          </UserDefined:CustomGridview>
        </td>        
      </tr>    
      </table>
         
    </InsertItemTemplate>
    
    <%-- edit item template --%>
    <EditItemTemplate>

      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
      <asp:HiddenField ID="txtSysNo" runat="server" Value='<%# Bind("CarPark_SysNo") %>' />
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
      <asp:HiddenField ID="txtSectionID"   runat="server" Value='<%# Bind("Section_ID") %>'/>

 <%-- buttons --%>
     <div class="buttons">
           
          <asp:Label ID="lblPageTitle" runat="server" Text="Item Car Park Information Entry Screen" CssClass="cssScreenTitle"/> 
          <asp:Button ID="btnLockMode" runat="server" Text="Edit Mode" class="cssButtonMid" CommandArgument="View" OnClick="btnLockMode_Click" CausesValidation="false"/>
          <asp:Button ID="btnSave" runat="server" CommandName="Update" Text="Save" class="cssButton"/>
          <asp:Button ID="btnSaveNew" runat="server" CommandName="Update" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
          <asp:Button ID="btnDelete" runat="server" CommandName="Delete" Text="Delete" class="cssButton" CausesValidation="false"/>      
          <asp:Button ID="btnAddNew" runat="server" Text="Add New" class="cssButton" OnClick="btnAddNew_Click" CausesValidation="false"/>
          <asp:Button ID="btnAudit" runat="server" Text="Audit" class="cssButton" OnClick="btnAudit_Click" CausesValidation="false" Style="display: none"/>
          <asp:Button ID="btnPrint" runat="server" Style="display: none" Text="Print" OnClick="btnPrint_Click" class="cssButton"/>
          <asp:Button ID="btnClose" runat="server" CommandName="Cancel" Text="Close"  CausesValidation="False" OnClick="btnClose_Click"  class="cssButton" />

           
    </div> <br /><br />    
      <table>
        <tr>
        <td class="cssLabel"><asp:label width="250px" ID="lblItem" runat="server" 
            Text="Item"/></td>
        <td>
          <asp:TextBox ID="txtItem" runat="server" Text='Car Park' Width="200px" 
            class="cssTextBoxReadOnly" ReadOnly="true" />
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblCode" runat="server" Text="Code"/></td>
        <td>
          <asp:TextBox ID="txtCode" runat="server" Text='<%# Bind("Item_Code") %>' 
            Width="200px" CssClass="cssTextBoxReadOnly" ReadOnly="true" />
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblCarPlateNo" runat="server" Text="Car Plate#"/></td>
        <td>
          <asp:TextBox ID="txtCarPlateNo" runat="server" Text='<%# Bind("CarPlate_No") %>' 
            Width="200px" MaxLength="30" class="cssTextBox" 
            CssClass="cssTextBox" />
          &nbsp;<asp:RequiredFieldValidator ID="rfvCarPlateNo" runat="server" 
            ControlToValidate="txtCarPlateNo" Display="None" 
            ErrorMessage="Please enter Car Plate# information" InitialValue="" Enabled ="false" />
          <ajaxToolkit:ValidatorCalloutExtender ID="rfvCarPlateNo_ValidatorCalloutExtender" 
            runat="Server" CloseImageUrl="~/images/icons/iconclose.gif" 
            HighlightCssClass="cssTextBoxError" TargetControlID="rfvCarPlateNo" 
            WarningIconImageUrl="~/images/icons/iconwarning.gif" Width="200px" />
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblIUCode" runat="server" Text="IU#"/></td>
        <td>
          <asp:TextBox ID="txtIUCode" runat="server" Text='<%# Bind("IU_Code") %>' 
            Width="200px" MaxLength="50" class="cssTextBox" />
          &nbsp;<asp:RequiredFieldValidator ID="rfvIUCode" runat="server" 
              ControlToValidate="txtIUCode" Display="None" 
              ErrorMessage="Please enter IU# information" InitialValue=""  Enabled ="false" />
            <ajaxToolkit:ValidatorCalloutExtender ID="rfvIUCode_ValidatorCalloutExtender" 
              runat="Server" CloseImageUrl="~/images/icons/iconclose.gif" 
              HighlightCssClass="cssTextBoxError" TargetControlID="rfvIUCode" 
              WarningIconImageUrl="~/images/icons/iconwarning.gif" Width="200px" />
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblStart" runat="server" Text="Start Date"/></td>
        <td>
          <asp:TextBox ID="txtStart" runat="server" Text='<%# Bind("PeriodStart_Date") %>' 
            Width="100px" MaxLength="11" class="cssTextBoxMandatory" />
          <ajaxToolkit:CalendarExtender ID="cexStart" runat="server" PopupButtonID="imgStart"
            TargetControlID="txtStart" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
          <asp:Image ID="imgStart" ImageUrl="~/images/calendar/calendar.jpg" runat="server" />
          <asp:RequiredFieldValidator ID="rfvStart" runat="server" 
              ControlToValidate="txtStart" Display="None" 
              ErrorMessage="Please enter Start Date information" InitialValue="" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceStart" 
            runat="Server" CloseImageUrl="~/images/icons/iconclose.gif" 
            HighlightCssClass="cssTextBoxError" TargetControlID="rfvStart" 
            WarningIconImageUrl="~/images/icons/iconwarning.gif" Width="200px" />
          <asp:CustomValidator ID="cfvStart" runat="server" ErrorMessage="Invalid date" 
            ClientValidationFunction="ValidateDate" Display= "None" ControlToValidate="txtStart" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceStart2" 
            runat="Server" TargetControlID="cfvStart" HighlightCssClass="cssTextBoxError" Width="200px" 
            WarningIconImageUrl="~/images/icons/iconwarning.gif" 
            CloseImageUrl="~/images/icons/iconclose.gif"  />
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblEnd" runat="server" Text="End Date"/></td>
        <td>
          <asp:TextBox ID="txtEnd" runat="server" Text='<%# Bind("PeriodEnd_Date") %>' 
            Width="100px" MaxLength="11" class="cssTextBox" />
          <ajaxToolkit:CalendarExtender ID="cexEnd" runat="server" PopupButtonID="imgEnd"
            TargetControlID="txtEnd" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
          <asp:Image ID="imgEnd" ImageUrl="~/images/calendar/calendar.jpg" runat="server" />
          <asp:CustomValidator ID="cfvEnd" runat="server" ErrorMessage="Invalid date" 
            ClientValidationFunction="ValidateDate" Display= "None" ControlToValidate="txtEnd" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceEnd" 
            runat="Server" TargetControlID="cfvEnd" HighlightCssClass="cssTextBoxError" Width="200px" 
            WarningIconImageUrl="~/images/icons/iconwarning.gif" 
            CloseImageUrl="~/images/icons/iconclose.gif"  />
          <asp:CustomValidator ID="cfvEnd2" runat="server" ErrorMessage="End date must be greated than start date." 
            ClientValidationFunction="ValidateEndDate" Display= "None" ControlToValidate="txtEnd" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceEnd2" 
            runat="Server" TargetControlID="cfvEnd2" HighlightCssClass="cssTextBoxError" Width="200px" 
            WarningIconImageUrl="~/images/icons/iconwarning.gif" 
            CloseImageUrl="~/images/icons/iconclose.gif"  />
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblCompany" runat="server" Text="Company"/></td>
        <td>
          <asp:HiddenField runat="server" ID="txtlstCompany" Value='<%# Bind("OwnedCompany_Code") %>' />
          <asp:DropDownList ID="lstCompany" 
            runat="server" class="cssDropdown" 
            DataSourceID="dtsOrgStruct" DataTextField="Short_Name" 
            DataValueField="OrgStruct_Code" ondatabound="lst_DataBound" Width="200px" />
          <asp:RequiredFieldValidator ID="rfvCompany" runat="server" 
            ControlToValidate="lstCompany" Display="None" 
            ErrorMessage="Please select Company information" InitialValue="" Enabled ="false" />
          <ajaxToolkit:ValidatorCalloutExtender ID="rfvCompany_ValidatorCalloutExtender" 
            runat="Server" CloseImageUrl="~/images/icons/iconclose.gif" 
            HighlightCssClass="cssTextBoxError" TargetControlID="rfvCompany" 
            WarningIconImageUrl="~/images/icons/iconwarning.gif" Width="200px" />
        </td>
      </tr>             
      <tr>
        <td class="cssLabel"><asp:label ID="lblStatus" runat="server" Text="Status"/></td>
        <td>
          <asp:HiddenField runat="server" ID="txtlstStatus" Value='<%# Bind("Status") %>' />
          <asp:DropDownList ID="lstStatus" runat="server" DataSourceID="dtsItemStatus" 
            DataTextField="Description" DataValueField="Code" Width="200px" 
            class="cssDropdownMandatory" ondatabound="lst_DataBound" />
          &nbsp;<asp:RequiredFieldValidator ID="rfvStatus" runat="server" 
            ControlToValidate="lstStatus" Display="None" 
            ErrorMessage="Please select Status information" InitialValue="" />
          <ajaxToolkit:ValidatorCalloutExtender ID="rfvStatus_ValidatorCalloutExtender" runat="Server" 
            TargetControlID="rfvStatus" HighlightCssClass="cssTextBoxError" Width="200px" 
            WarningIconImageUrl="~/images/icons/iconwarning.gif" 
            CloseImageUrl="~/images/icons/iconclose.gif" />
        </td>            
      </tr>
      </tr>
        <tr>
          <td class="cssLabel">
            <asp:Label ID="lblRemark" runat="server" Text="Remark" />
          </td>
          <td>
            <asp:TextBox ID="txtRemark" runat="server" class="cssTextBox" 
              MaxLength="2000" Text='<%# Bind("Remark") %>' 
              Width="400px" Height="100px" Rows="4" TextMode="MultiLine" />
            <asp:RegularExpressionValidator ID="revRemark" runat="server" 
              ErrorMessage="Please enter text not more than 2000 characters." 
              Display= "None" ControlToValidate="txtRemark" ValidationExpression="^[\s\S]{0,2000}$" />
            <ajaxToolkit:ValidatorCalloutExtender ID="vceRemark" runat="Server" 
              TargetControlID="revRemark" HighlightCssClass="cssTextBoxError" 
              Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" 
              CloseImageUrl="~/images/icons/iconclose.gif"  />            
          </td>
        </tr>
      </table>

      <%-- Item Car Park Detail --%>
      <table width="80%">
      <tr>
        <td>
          <asp:Label runat="server" ID="lblDetail" style="font-weight:bold" 
            Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ItemCarParkDetail, "Alternate Car")%>' />
        </td>
        <td align="right">
          <asp:Button runat="server" CssClass="cssButtonLong" style="margin-bottom:5px" ID="btnDetailAddNew" 
            Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonAddNew & " " & Resources.Caption.ItemCarParkDetail, "Add New Alternate Car")%>' 
            OnClick="btnDetailAddNew_Click" CausesValidation="false" />
        </td>
      </tr>
      <tr>
        <td colspan="2">
          <UserDefined:CustomGridview ID="gvwDetail" runat="server" CellPadding="4" PagerSettings-Position="Top"
            GridLines="Both" AllowPaging="False" PageSize="10" AllowSorting="false" EmptyDataText='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.GridNoRecord, "There is no record found")%>'
            AutoGenerateColumns="false" CssClass="cssGridView" HeaderStyle-CssClass="cssGridViewHeader"
            RowStyle-CssClass="cssGridViewRow" AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
            PagerStyle-CssClass="cssGridPager" EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
            OnRowDataBound="gvwDetail_RowDataBound" RowStyle-VerticalAlign="Top">
            <Columns>
              <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="80" ItemStyle-Wrap="false">
                <HeaderTemplate>
                  <%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ItemCarParkDetailPeriodStartDate, "Start")%></HeaderTemplate>
                <ItemTemplate>
                  <%# Eval("PeriodStart_Date") %></ItemTemplate>
                <EditItemTemplate>
                  <asp:TextBox Width="80px" runat="server" ID="txtStart" Text='<%# Eval("PeriodStart_Date") %>'
                    CssClass="cssTextBoxMandatory" />
                  <ajaxToolkit:CalendarExtender ID="cexStart" runat="server" PopupButtonID="imgStart"
                    TargetControlID="txtStart" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
                  <asp:Image ID="imgStart" ImageUrl="~/images/calendar/calendar.jpg" runat="server" />
                  <asp:RequiredFieldValidator ValidationGroup="detail" ID="rfvStart" runat="server"
                    ControlToValidate="txtStart" 
                    ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.ItemCarParkDetailPeriodStartDateRequired,"Please enter Start information") %>'
                    Display="None" />
                  <ajaxToolkit:ValidatorCalloutExtender ID="vceRfvStart" runat="Server" TargetControlID="rfvStart"
                    HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif"
                    CloseImageUrl="~/images/icons/iconclose.gif" />
                  <asp:CustomValidator ID="cvStart" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.ItemCarParkDetailInvalidDate,"Invalid date") %>'
                    ClientValidationFunction="ValidateDate" Display="None" ControlToValidate="txtStart"
                    ValidationGroup="detail" />
                  <ajaxToolkit:ValidatorCalloutExtender ID="vceStart" runat="Server" TargetControlID="cvStart"
                    HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif"
                    CloseImageUrl="~/images/icons/iconclose.gif" />
                </EditItemTemplate>
              </asp:TemplateField>
              <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="80" ItemStyle-Wrap="false">
                <HeaderTemplate>
                  <%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ItemCarParkDetailPeriodEndDate, "End")%></HeaderTemplate>
                <ItemTemplate>
                  <%# Eval("PeriodEnd_Date") %></ItemTemplate>
                <EditItemTemplate>
                  <asp:TextBox Width="80px" runat="server" ID="txtEnd" Text='<%# Eval("PeriodEnd_Date") %>'
                    CssClass="cssTextBox" />
                  <ajaxToolkit:CalendarExtender ID="cexEnd" runat="server" PopupButtonID="imgEnd" TargetControlID="txtEnd"
                    CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
                  <asp:Image ID="imgEnd" ImageUrl="~/images/calendar/calendar.jpg" runat="server" />
                  <asp:CustomValidator ID="cvEnd" runat="server" 
                    ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.ItemCarParkDetailInvalidDate,"Invalid date") %>'
                    ClientValidationFunction="ValidateDate" Display="None" ControlToValidate="txtEnd"
                    ValidationGroup="detail" />
                  <ajaxToolkit:ValidatorCalloutExtender ID="vceEnd" runat="Server" TargetControlID="cvEnd"
                    HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif"
                    CloseImageUrl="~/images/icons/iconclose.gif" />
                  <asp:CustomValidator ID="cvEnd2" runat="server" 
                    ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.ItemCarParkDetailInvalidPeriodEndDate,"End date must be greater than Start date") %>'
                    ClientValidationFunction="ValidateEndDate" Display="None" ControlToValidate="txtEnd"
                    ValidationGroup="detail" />
                  <ajaxToolkit:ValidatorCalloutExtender ID="vceEnd2" runat="Server" TargetControlID="cvEnd2"
                    HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif"
                    CloseImageUrl="~/images/icons/iconclose.gif" />
                </EditItemTemplate>
              </asp:TemplateField>
              <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="100">
                <HeaderTemplate>
                  <%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ItemCarParkDetailCarPlateNo, "Car Plate#")%></HeaderTemplate>
                <ItemTemplate><%#HttpUtility.HtmlEncode(Eval("CarPlate_No"))%></ItemTemplate>
                <EditItemTemplate>
                  <asp:TextBox runat="server" MaxLength="30" Width="100px" ID="txtCarPlateNo"
                    Text='<%# Eval("CarPlate_No") %>' CssClass="cssTextBoxMandatory" />
                  <asp:RequiredFieldValidator ValidationGroup="detail" ID="rfvCarPlateNo" runat="server"
                    ControlToValidate="txtCarPlateNo" 
                    ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.ItemCarParkDetailCarPlateNoRequired,"Please enter Car Plate# information") %>'
                    Display="None" />
                  <ajaxToolkit:ValidatorCalloutExtender ID="vceCarPlateNo" runat="Server" TargetControlID="rfvCarPlateNo"
                    HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif"
                    CloseImageUrl="~/images/icons/iconclose.gif" />
                </EditItemTemplate>
              </asp:TemplateField>
              <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="130">
                <HeaderTemplate>
                  <%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ItemCarParkDetailIUCode, "IU#")%></HeaderTemplate>
                <ItemTemplate><%#HttpUtility.HtmlEncode(Eval("IU_Code"))%></ItemTemplate>
                <EditItemTemplate>
                  <asp:TextBox runat="server" MaxLength="50" Width="130px" ID="txtIUCode"
                    Text='<%# Eval("IU_Code") %>' CssClass="cssTextBoxMandatory" />
                  <asp:RequiredFieldValidator ValidationGroup="detail" ID="rfvIUCode" runat="server"
                    ControlToValidate="txtIUCode" 
                    ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.ItemCarParkDetailIUCodeRequired,"Please enter IU# information") %>'
                    Display="None" />
                  <ajaxToolkit:ValidatorCalloutExtender ID="vceIUCode" runat="Server" TargetControlID="rfvIUCode"
                    HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif"
                    CloseImageUrl="~/images/icons/iconclose.gif" />
                </EditItemTemplate>
              </asp:TemplateField>
              <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="170">
                <HeaderTemplate>
                  <%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ItemCarParkDetailRemark, "Remark")%></HeaderTemplate>
                <ItemTemplate>
                  <pre style="width: 170px; min-height: 20px; max-height: 50px; margin: 0; padding: 0; overflow: auto;"><%#HttpUtility.HtmlEncode(Eval("Remark"))%></pre>
                </ItemTemplate>
                <EditItemTemplate>
                  <asp:TextBox MaxLength="2000" Width="170px" Height="50px" runat="server" ID="txtRemark"
                    TextMode="MultiLine" Text='<%# Eval("Remark") %>' CssClass="cssTextBox" />
                  <asp:RegularExpressionValidator ID="revRemark" runat="server" 
                    ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.ItemCarParkDetailRemarkMaxChars, "Please enter text not more than 2000 characters.")%>'
                    Display="None" ControlToValidate="txtRemark" ValidationExpression="^[\s\S]{0,2000}$"
                    ValidationGroup="detail" />
                  <ajaxToolkit:ValidatorCalloutExtender ID="vceRemark" runat="Server" TargetControlID="revRemark"
                    HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif"
                    CloseImageUrl="~/images/icons/iconclose.gif" />
                </EditItemTemplate>
              </asp:TemplateField>
              <asp:TemplateField ItemStyle-Width="10" ItemStyle-Wrap="false">
                <ItemTemplate>
                  <asp:Button runat="server" CssClass="cssButton" ID="btnEdit" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonEdit,"Edit") %>'
                    OnClick="btnDetailEdit_Click" CausesValidation="false" />
                  <asp:Button runat="server" CssClass="cssButton" ID="btnDelete" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonDelete,"Delete") %>'
                    OnClick="btnDetailDelete_Click" CausesValidation="false" />
                  <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDelete"
                    DisplayModalPopupID="mpeDelete" />
                  <ajaxToolkit:ModalPopupExtender ID="mpeDelete" runat="server" TargetControlID="btnDelete"
                    PopupControlID="pnlDelete" OkControlID="btnDeleteOK" CancelControlID="btnDeleteCancel"
                    BackgroundCssClass="cssPopupModalBackground" />
                  <asp:Panel ID="pnlDelete" runat="server" CssClass="cssModalPopup" Style="display: none">
                    <table style="width: 100%; text-align: left">
                      <tr>
                        <td style="width: 50px">
                          <asp:Image runat="server" ID="imgDeleteIcon" ImageUrl="~/images/icons/iconConfirmation.gif" />
                        </td>
                        <td>
                          <asp:Label runat="server" ID="lblDeleteTitle" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.Confirmation,"Confirmation") %>' />
                        </td>
                      </tr>
                    </table>
                    .............................................................................................................................
                    <br />
                    <br />
                    <center>
                      <asp:Literal runat="server" ID="litDeleteConfirmation" Text="Do you want to delete this record?" /></center>
                    <div style="text-align: center;">
                      <br>
                      <br>
                      <asp:Button ID="btnDeleteOK" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonOK,"OK") %>'
                        class="cssButton" CausesValidation="false" />
                      <asp:Button ID="btnDeleteCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonCancel,"Cancel") %>'
                        class="cssButton" CausesValidation="false" />
                    </div>
                  </asp:Panel>
                </ItemTemplate>
                <EditItemTemplate>
                  <asp:Button runat="server" CssClass="cssButton" ID="btnAdd" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonAdd,"Add") %>'
                    OnClick="btnDetailAdd_Click" ValidationGroup="detail" />
                  <asp:Button runat="server" CssClass="cssButton" ID="btnUpdate" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonUpdate,"Update") %>'
                    OnClick="btnDetailUpdate_Click" ValidationGroup="detail" />
                  <asp:Button runat="server" CssClass="cssButton" ID="btnCancel" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonCancel,"Cancel") %>'
                    OnClick="btnDetailCancel_Click" CausesValidation="false" />
                </EditItemTemplate>
              </asp:TemplateField>
            </Columns>
          </UserDefined:CustomGridview>
        </td>        
      </tr>    
      </table>
      
       <UserDefined:HandoverList runat="server" ID="ucHandover" />   
                               
      <div style="text-align:right;">
        <br>
        <%-- 
        <asp:UpdatePanel ID="udpMaster" runat="server">
        <ContentTemplate> 
        --%>
          
          

          <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDelete" DisplayModalPopupID="mpeDelete"/>                   
          <ajaxtoolkit:ModalPopupExtender ID="mpeDelete"  runat="server" TargetControlID="btnDelete" PopupControlID="pnlDelete" OkControlID="btnDeleteOK" CancelControlID="btnDeleteCancel"  BackgroundCssClass="cssPopupModalBackground" />

          <asp:Panel ID="pnlDelete" runat="server" CssClass="cssModalPopup" Style="display: none">
            <table style="width:100%; text-align:left">
            <tr>
              <td style="width:50px"><asp:Image runat="server" ID="imgDeleteIcon" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
              <td><asp:Label runat="server" ID="lblDeleteTitle" Text="Confirmation"/></td>
            </tr>
            </table>
            .............................................................................................................................
            <br /><br />
            <center><asp:Literal runat="server" ID="litDeleteConfirmation" Text="Do you want to delete this record?"/></center>
            <div style="text-align: center;">
              <br><br>
              <asp:Button ID="btnDeleteOK"     runat="server" Text="Delete" class="cssButton" CausesValidation="false" />
              <asp:Button ID="btnDeleteCancel" runat="server" Text="Cancel" class="cssButton" CausesValidation="false" />
            </div>
          </asp:Panel>                  
          
         
        <%--
        </ContentTemplate>
        </asp:UpdatePanel>
        --%>
        
        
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
