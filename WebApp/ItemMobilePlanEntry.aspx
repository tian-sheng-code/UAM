<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeFile="ItemMobilePlanEntry.aspx.vb" Inherits="ItemMobilePlanEntry" ValidateRequest="false" MaintainScrollPositionOnPostback="true" %>
<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup"        TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/HandoverList.ascx" TagName="HandoverList" TagPrefix="UserDefined" %>

<asp:Content ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager runat="server" />

  <%-- main data --%>
  <asp:ObjectDataSource ID="dtsMaster" runat="server" 
    DataObjectTypeName="ItemMobilePlan" TypeName="ItemMobilePlanManager"
       SelectMethod="GetItemMobilePlan"
       InsertMethod="InsertUpdateItemMobilePlan" 
       UpdateMethod="InsertUpdateItemMobilePlan" 
       DeleteMethod="DeleteItemMobilePlan">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrCode"        QueryStringField="id"   Type="String" />
      <asp:Parameter            Name="rObjMessage"     Direction="InputOutput" Type="Object" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <%-- status --%>
  <asp:ObjectDataSource ID="dtsItemStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:Parameter Name="rStrSourceTable" DefaultValue="SYSITEMMOBILEPLANHEADSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <%-- detail status --%>
  <asp:ObjectDataSource ID="dtsDetailStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:Parameter Name="rStrSourceTable" DefaultValue="SYSITEMMOBILEPLANDETAILSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <%-- value added --%>
  <asp:ObjectDataSource ID="dtsValueAdded" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:Parameter Name="rStrSourceTable" DefaultValue="MASTERMOBILEPLANVALUEADD" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
  <%-- mobile provider --%>
  <asp:ObjectDataSource ID="dtsMobileProvider" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:Parameter Name="rStrSourceTable" DefaultValue="MASTERMOBILEPROVIDER" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
  <%-- yes no --%>
  <asp:ObjectDataSource ID="dtsYesNo" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:Parameter Name="rStrSourceTable" DefaultValue="SYSYESNO" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <%-- company --%>
  <asp:ObjectDataSource ID="dtsOrgStruct" runat="server" SelectMethod="GetOrgStructList" TypeName="OrgStructManager">
  </asp:ObjectDataSource>


  <%-- Phone --%>
  <asp:ObjectDataSource ID="dtsPhoneList" runat="server"  TypeName="ItemMobilePhoneManager"
       SelectMethod="GetItemMobilePhoneFromPlan" >
    <SelectParameters>
      <asp:QueryStringParameter   Name="rStrItemSysNo"   QueryStringField="sysno"        DefaultValue  =""   Type="String" />
      <asp:Parameter            Name="rStrSort"       DefaultValue  ="" Type="Object" />
      <asp:Parameter            Name="rObjMessage"     Direction="InputOutput" Type="Object" />
    </SelectParameters>    
  </asp:ObjectDataSource>


  <UserDefined:CustomFormView ID="frmMaster" runat="server" DataSourceID="dtsMaster">

    <%-- insert item template --%>
    <InsertItemTemplate>
    
      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />   
      <asp:HiddenField ID="txtSaveNew"     runat="server" /> 
              <%-- buttons --%>
     <div class="buttons">
      
        <asp:Label ID="lblPageTitle" runat="server" Text="Item Mobile Plan Information Entry Screen" CssClass="cssScreenTitle"/> 
        <asp:Button ID="btnSave" runat="server" CommandName="Insert" Text="Save" class="cssButton" />
        <asp:Button ID="btnSaveNew" runat="server" CommandName="Insert" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
        <asp:Button ID="btnClose"   runat="server" CommandName="Cancel"  Text="Close" class="cssButton" CausesValidation="False" OnClick="btnClose_Click" />
     </div>      
           
         <br /><br />

      <table>
      <tr>
        <td class="cssLabel"><asp:label width="250px" ID="lblItem" runat="server" 
            Text="Item"/></td>
        <td>
          <asp:TextBox ID="txtItem" runat="server" Text='Mobile Plan' Width="200px" class="cssTextBoxReadOnly" ReadOnly="true" />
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
        <td class="cssLabel"><asp:label ID="lblCompany" runat="server" Text="Company"/></td>
        <td>
          <asp:DropDownList ID="lstCompany" 
            runat="server" class="cssDropdownMandatory" 
            DataSourceID="dtsOrgStruct" DataTextField="Short_Name" 
            DataValueField="OrgStruct_Code" ondatabound="lst_DataBound" 
            SelectedValue='<%# Bind("OwnedCompany_Code") %>' Width="200px" />
          &nbsp;<asp:RequiredFieldValidator ID="rfvCompany" runat="server" 
            ControlToValidate="lstCompany" Display="None" 
            ErrorMessage="Please select Company information" InitialValue="" />
          <ajaxToolkit:ValidatorCalloutExtender ID="rfvCompany_ValidatorCalloutExtender" 
            runat="Server" CloseImageUrl="~/images/icons/iconclose.gif" 
            HighlightCssClass="cssTextBoxError" TargetControlID="rfvCompany" 
            WarningIconImageUrl="~/images/icons/iconwarning.gif" Width="200px" />
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblAccountNo" runat="server" Text="Account No"/></td>
        <td>
          <asp:TextBox ID="txtAccountNo" runat="server" Text='<%# Bind("Account_Number") %>' 
            Width="200px" MaxLength="25" class="cssTextBox" 
            CssClass="cssTextBoxMandatory" />
          &nbsp;<asp:RequiredFieldValidator ID="rfvAccountNo" runat="server" 
            ControlToValidate="txtAccountNo" Display="None" 
            ErrorMessage="Please enter Account No information" InitialValue="" />
          <ajaxToolkit:ValidatorCalloutExtender ID="rfvAccountNo_ValidatorCalloutExtender" 
            runat="Server" CloseImageUrl="~/images/icons/iconclose.gif" 
            HighlightCssClass="cssTextBoxError" TargetControlID="rfvAccountNo" 
            WarningIconImageUrl="~/images/icons/iconwarning.gif" Width="200px" />
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblPhoneNo" runat="server" Text="Phone No"/></td>
        <td>
          <asp:TextBox ID="txtPhoneNo" runat="server" Text='<%# Bind("Phone_Number") %>' 
            Width="200px" MaxLength="15" class="cssTextBoxMandatory" />
          &nbsp;<asp:RequiredFieldValidator ID="rfvPhoneNo" runat="server" 
              ControlToValidate="txtPhoneNo" Display="None" 
              ErrorMessage="Please enter Phone No information" InitialValue="" />
            <ajaxToolkit:ValidatorCalloutExtender ID="rfvPhoneNo_ValidatorCalloutExtender" 
              runat="Server" CloseImageUrl="~/images/icons/iconclose.gif" 
              HighlightCssClass="cssTextBoxError" TargetControlID="rfvPhoneNo" 
              WarningIconImageUrl="~/images/icons/iconwarning.gif" Width="200px" />
           <asp:RegularExpressionValidator ID="revPhoneNo" runat="server" 
            ControlToValidate="txtPhoneNo" Display="None" ValidationExpression="^[+0-9]{0,1}[0-9]{8,20}"
            ErrorMessage="Please enter a valid number" InitialValue="" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vcePhoneNo" 
            runat="Server" CloseImageUrl="~/images/icons/iconclose.gif" 
            HighlightCssClass="cssTextBoxError" TargetControlID="revPhoneNo" 
            WarningIconImageUrl="~/images/icons/iconwarning.gif" Width="200px" />
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblProvider" runat="server" Text="Provider"/></td>
        <td>
          <asp:DropDownList ID="lstProvider" runat="server" DataSourceID="dtsMobileProvider" 
            DataTextField="Description" DataValueField="Code" Width="200px" 
            class="cssDropdownMandatory" ondatabound="lst_DataBound" 
            SelectedValue='<%# Bind("ItemMobileProvider_Code") %>'/>
          <asp:RequiredFieldValidator ID="rfvProvider" runat="server" 
            ControlToValidate="lstProvider" ErrorMessage="Please select Provider information" 
            Display="None" InitialValue=""/>
          <ajaxToolkit:ValidatorCalloutExtender ID="rfvProvider_ValidatorCalloutExtender" runat="Server" 
            TargetControlID="rfvProvider" HighlightCssClass="cssTextBoxError" Width="200px" 
            WarningIconImageUrl="~/images/icons/iconwarning.gif" 
            CloseImageUrl="~/images/icons/iconclose.gif" />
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
      </table>

      <%-- Item Mobile Plan Detail --%>
      <table width="100%">
      <tr>
        <td>
          <asp:Label runat="server" ID="lblPlan" style="font-weight:bold" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ItemMobilePlanDetail,"Plan Detail") %>' />
        </td>
        <td align="right">
          <asp:Button runat="server" CssClass="cssButtonSemiLong" style="margin-bottom:5px" ID="btnDetailAddNew" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonAddNewPlanDetail, "Add New Plan Detail")%>' OnClick="btnDetailAddNew_Click" CausesValidation="false" />
        </td>
      </tr>
      <tr>
        <td colspan="2">
          <UserDefined:CustomGridview id="gvwDetail" runat="server" 
            CellPadding="4"  
            PagerSettings-Position="Top"                   
            GridLines="Both" 
            AllowPaging="False" 
            PageSize="10"
            AllowSorting="false"
            EmptyDataText='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.GridNoRecord, "There is no record found")%>'                                           
            AutoGenerateColumns="false"                                                                                 
            CssClass="cssGridView" 
            HeaderStyle-CssClass="cssGridViewHeader" 
            RowStyle-CssClass="cssGridViewRow"
            AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
            PagerStyle-CssClass="cssGridPager"
            EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
            OnRowDataBound="gvwDetail_RowDataBound"
            RowStyle-VerticalAlign="Top">            
            <Columns>
              <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="50">
                <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ItemMobilePlanDetailContractStatus,"Contract") %></HeaderTemplate>
                <ItemTemplate><%# Eval("Contract_Status_Desc") %>&nbsp;</ItemTemplate>
                <EditItemTemplate>
                  <%# Eval("Contract_Status_Desc") %>&nbsp;
                  <%-- %><asp:DropDownList runat="server" ID="lstContract" DataSourceID="dtsYesNo" DataTextField="Description" DataValueField="Code" SelectedValue='<%# Eval("Contract_Status") %>' AppendDataBoundItems="true" CssClass="cssDropdownMandatory">
                    <asp:ListItem />
                  </asp:DropDownList>                  
                  <asp:RequiredFieldValidator ValidationGroup="detail" ID="rfvContract" runat="server" ControlToValidate="lstContract" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.ItemMobilePlanDetailContractStatusRequired,"Please select Contract information") %>' Display="None"/>
                  <ajaxToolkit:ValidatorCalloutExtender ID="vceContract" runat="Server" TargetControlID="rfvContract" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
                  --%>
                </EditItemTemplate>
              </asp:TemplateField>
              <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="170" SortExpression="Plan_Description" >
                <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ItemMobilePlanDetailPlanDescription,"Services") %></HeaderTemplate>
                <ItemTemplate><pre style="width:170px;max-height:100px;margin:0;padding:0;overflow:auto;"><%#HttpUtility.HtmlEncode(Eval("Plan_Description"))%></pre></ItemTemplate>                  
                <EditItemTemplate>
                  <asp:TextBox runat="server" MaxLength="2000" Height="100px" width="170px"  ID="txtPlan" Text='<%# Eval("Plan_Description") %>' TextMode="MultiLine" CssClass="cssTextBoxMandatory" />
                  <asp:RequiredFieldValidator ValidationGroup="detail" ID="rfvPlan" runat="server" ControlToValidate="txtPlan" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.ItemMobilePlanDetailPlanDescriptionRequired,"Please enter Services information") %>' Display="None"/>
                  <ajaxToolkit:ValidatorCalloutExtender ID="vcePlan" runat="Server" TargetControlID="rfvPlan" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
                  <asp:RegularExpressionValidator ID="revPlan" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.ItemMobilePlanDetailPlanDescriptionMaxChars, "Please enter text not more than 2000 characters.")%>' Display= "None" ControlToValidate="txtPlan" ValidationExpression="^[\s\S]{0,2000}$" ValidationGroup="detail" />
                  <ajaxToolkit:ValidatorCalloutExtender ID="vcePlan2" runat="Server" TargetControlID="revPlan" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif"  />            
                </EditItemTemplate>
              </asp:TemplateField>
              <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="80" ItemStyle-Wrap="false">
                <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ItemMobilePlanDetailPeriodStartDate,"Start") %></HeaderTemplate>
                <ItemTemplate><%# Eval("PeriodStart_Date") %></ItemTemplate>
                <EditItemTemplate>
                  <asp:TextBox Width="80px" runat="server" ID="txtStart" Text='<%# Eval("PeriodStart_Date") %>' CssClass="cssTextBoxMandatory" />
                  <ajaxToolkit:CalendarExtender ID="cexStart" runat="server" PopupButtonID="imgStart"
                    TargetControlID="txtStart" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
                  <asp:Image ID="imgStart" ImageUrl="~/images/calendar/calendar.jpg" runat="server" />
                  <asp:RequiredFieldValidator ValidationGroup="detail" ID="rfvStart" runat="server" ControlToValidate="txtStart" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.ItemMobilePlanDetailPeriodStartDateRequired,"Please enter Start information") %>' Display="None"/>
                  <ajaxToolkit:ValidatorCalloutExtender ID="vceRfvStart" runat="Server" TargetControlID="rfvStart" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
                  <asp:CustomValidator ID="cvStart" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.ItemMobilePlanDetailInvalidDate,"Invalid date") %>' ClientValidationFunction="ValidateDate" Display= "None" ControlToValidate="txtStart" ValidationGroup="detail" />
                  <ajaxToolkit:ValidatorCalloutExtender ID="vceStart" runat="Server" TargetControlID="cvStart" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif"  />
                </EditItemTemplate>
              </asp:TemplateField>
              <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="80" ItemStyle-Wrap="false">
                <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ItemMobilePlanDetailPeriodEndDate,"End") %></HeaderTemplate>
                <ItemTemplate><%# Eval("PeriodEnd_Date") %></ItemTemplate>
                <EditItemTemplate>
                  <asp:TextBox Width="80px" runat="server" ID="txtEnd" Text='<%# Eval("PeriodEnd_Date") %>' CssClass="cssTextBox" />
                  <ajaxToolkit:CalendarExtender ID="cexEnd" runat="server" PopupButtonID="imgEnd"
                    TargetControlID="txtEnd" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
                  <asp:Image ID="imgEnd" ImageUrl="~/images/calendar/calendar.jpg" runat="server" />
                  <asp:CustomValidator ID="cvEnd" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.ItemMobilePlanDetailInvalidDate,"Invalid date") %>' ClientValidationFunction="ValidateDate" Display= "None" ControlToValidate="txtEnd" ValidationGroup="detail" />
                  <ajaxToolkit:ValidatorCalloutExtender ID="vceEnd" runat="Server" TargetControlID="cvEnd" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif"  />
                  <asp:CustomValidator ID="cvEnd2" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.ItemMobilePlanDetailInvalidPeriodEndDate,"End date must be greater than Start date") %>' ClientValidationFunction="ValidateEndDate" Display= "None" ControlToValidate="txtEnd" ValidationGroup="detail" />
                  <ajaxToolkit:ValidatorCalloutExtender ID="vceEnd2" runat="Server" TargetControlID="cvEnd2" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif"  />
                </EditItemTemplate>
              </asp:TemplateField>
              <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="80" ItemStyle-Wrap="false">
                <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ItemMobilePlanDetailRecontractEligibilityDate, "Recontract Date")%></HeaderTemplate>
                <ItemTemplate><%# Eval("RecontractEligibility_Date") %></ItemTemplate>
                <EditItemTemplate>
                  <asp:TextBox Width="80px" runat="server" ID="txtRecontract" Text='<%# Eval("RecontractEligibility_Date") %>' CssClass="cssTextBox" />
                  <ajaxToolkit:CalendarExtender ID="cexRecontract" runat="server" PopupButtonID="imgRecontract"
                    TargetControlID="txtRecontract" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
                  <asp:Image ID="imgRecontract" ImageUrl="~/images/calendar/calendar.jpg" runat="server" />
                  <asp:CustomValidator ID="cvRecontract" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.ItemMobilePlanDetailInvalidDate,"Invalid date") %>' ClientValidationFunction="ValidateDate" Display= "None" ControlToValidate="txtRecontract" ValidationGroup="detail" />
                  <ajaxToolkit:ValidatorCalloutExtender ID="vceRecontract" runat="Server" TargetControlID="cvRecontract" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif"  />
                  <asp:CustomValidator ID="cvRecontract2" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.ItemMobilePlanDetailInvalidRecontractEligibilityDate,"Recontract date must be greater than Start date") %>' ClientValidationFunction="ValidateRecontractDate" Display= "None" ControlToValidate="txtRecontract" ValidationGroup="detail" />
                  <ajaxToolkit:ValidatorCalloutExtender ID="vceRecontract2" runat="Server" TargetControlID="cvRecontract2" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif"  />
                </EditItemTemplate>
              </asp:TemplateField>
              <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="80">
                <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ItemMobilePlanDetailStatus,"Status") %></HeaderTemplate>
                <ItemTemplate><%# Eval("Status_Desc") %></ItemTemplate>
                <EditItemTemplate>
                  <asp:DropDownList runat="server" ID="lstDetailStatus" DataSourceID="dtsDetailStatus" DataTextField="Description" DataValueField="Code" SelectedValue='<%# Eval("Status") %>' AppendDataBoundItems="true" CssClass="cssDropdownMandatory">
                    <asp:ListItem />
                  </asp:DropDownList>                  
                  <asp:RequiredFieldValidator ValidationGroup="detail" ID="rfvStatus" runat="server" ControlToValidate="lstDetailStatus" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.ItemMobilePlanDetailStatusRequired,"Please select Status information") %>' Display="None"/>
                  <ajaxToolkit:ValidatorCalloutExtender ID="vceStatus" runat="Server" TargetControlID="rfvStatus" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
                </EditItemTemplate>
              </asp:TemplateField>
              <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="80">
                <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ItemMobilePlanDetailSimCardNumber,"SIM Card No") %></HeaderTemplate>
                <ItemTemplate><%#HttpUtility.HtmlEncode(Eval("SimCard_Number"))%></ItemTemplate>
                <EditItemTemplate>
                  <asp:TextBox Width="80px" runat="server" MaxLength="20" ID="txtSIM" Text='<%# Eval("SimCard_Number") %>' CssClass="cssTextBox" />
                </EditItemTemplate>
              </asp:TemplateField>
              <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="80">
                <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ItemMobilePlanDetailComeWithMobilePhone,"Has Phone") %></HeaderTemplate>
                <ItemTemplate><%#Eval("ComeWithMobilePhone_Desc")%></ItemTemplate>
                <EditItemTemplate>
                  <asp:DropDownList runat="server" ID="lstPhone" DataSourceID="dtsYesNo" DataTextField="Description" DataValueField="Code" SelectedValue='<%# Eval("ComeWithMobilePhone") %>' AppendDataBoundItems="true" CssClass="cssDropdown">
                    <asp:ListItem />
                  </asp:DropDownList>                  
                </EditItemTemplate>
              </asp:TemplateField>
              <asp:TemplateField ItemStyle-HorizontalAlign="Left" Visible="false" ItemStyle-Width="80"> 
                <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ItemMobilePlanDetailMobilePhoneIssued,"Phone Issued") %></HeaderTemplate>
                <ItemTemplate><%#Eval("MobilePhoneIssued_Desc")%></ItemTemplate>
                <EditItemTemplate>
                  <asp:DropDownList runat="server" ID="lstIssued" DataSourceID="dtsYesNo" DataTextField="Description" DataValueField="Code" SelectedValue='<%# Eval("MobilePhoneIssued") %>' AppendDataBoundItems="true" CssClass="cssDropdown">
                    <asp:ListItem />
                  </asp:DropDownList>                  
                </EditItemTemplate>
              </asp:TemplateField>
              <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="170"> 
                <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ItemMobilePlanDetailRemark, "Remark")%></HeaderTemplate>
                <ItemTemplate><pre style="width:170px;max-height:100px;margin:0;padding:0;overflow:auto;"><%#HttpUtility.HtmlEncode(Eval("Remark"))%></pre></ItemTemplate>
                <EditItemTemplate>
                  <asp:TextBox MaxLength="2000" Width="170px" Height="100px" runat="server" ID="txtRemark" TextMode="MultiLine" Text='<%# Eval("Remark") %>' CssClass="cssTextBox" />
                  <asp:RegularExpressionValidator ID="revRemark" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.ItemMobilePlanDetailRemarkMaxChars, "Please enter text not more than 2000 characters.")%>' Display= "None" ControlToValidate="txtRemark" ValidationExpression="^[\s\S]{0,2000}$" ValidationGroup="detail" />
                  <ajaxToolkit:ValidatorCalloutExtender ID="vceRemark" runat="Server" TargetControlID="revRemark" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif"  />            
                </EditItemTemplate>
              </asp:TemplateField>
              <asp:TemplateField ItemStyle-Width="10" ItemStyle-Wrap="false">
                <ItemTemplate>
                  <asp:Button runat="server" CssClass="cssButton" ID="btnEdit" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonEdit,"Edit") %>' OnClick="btnDetailEdit_Click" CausesValidation="false" />
                  <asp:Button runat="server" CssClass="cssButton" ID="btnDelete" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonDelete,"Delete") %>' OnClick="btnDetailDelete_Click" CausesValidation="false" />
                  <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDelete" DisplayModalPopupID="mpeDelete"/>                   
                  <ajaxtoolkit:ModalPopupExtender ID="mpeDelete"  runat="server" TargetControlID="btnDelete" PopupControlID="pnlDelete" 
                    OkControlID="btnDeleteOK" CancelControlID="btnDeleteCancel" 
                    BackgroundCssClass="cssPopupModalBackground" />

                  <asp:Panel ID="pnlDelete" runat="server" CssClass="cssModalPopup" Style="display: none">
                    <table style="width:100%; text-align:left">
                    <tr>
                      <td style="width:50px"><asp:Image runat="server" ID="imgDeleteIcon" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
                      <td><asp:Label runat="server" ID="lblDeleteTitle" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.Confirmation,"Confirmation") %>'/></td>
                    </tr>
                    </table>
                    .............................................................................................................................
                    <br /><br />
                    <center><asp:Literal runat="server" ID="litDeleteConfirmation" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.DeleteConfirmation , "Do you want to delete this record?")%>'/></center>
                    <div style="text-align: center;">
                      <br><br>
                      <asp:Button ID="btnDeleteOK"     runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonOK,"OK") %>' class="cssButton" CausesValidation="false" />
                      <asp:Button ID="btnDeleteCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonCancel,"Cancel") %>' class="cssButton" CausesValidation="false" />
                    </div>
                  </asp:Panel>           
                </ItemTemplate>
                <EditItemTemplate>
                  <asp:Button runat="server" CssClass="cssButton" ID="btnAdd" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonAdd,"Add") %>' OnClick="btnDetailAdd_Click" ValidationGroup="detail"/>
                  <asp:Button runat="server" CssClass="cssButton" ID="btnUpdate" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonUpdate,"Update") %>' OnClick="btnDetailUpdate_Click" ValidationGroup="detail"/>
                  <asp:Button runat="server" CssClass="cssButton" ID="btnCancel" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonCancel,"Cancel") %>' OnClick="btnDetailCancel_Click" CausesValidation="false" />                  
                </EditItemTemplate>
              </asp:TemplateField>
            </Columns>  
          </UserDefined:CustomGridview> 
        </td>        
      </tr>    
      </table>
             
      <%-- Item Mobile Plan Value Added --%>
      <table width="50%">
      <tr>
        <td>
          <asp:Label runat="server" ID="lblValueAdded" style="font-weight:bold" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ItemMobilePlanValueadded, "Value Added Service")%>' />
        </td>
        <td align="right">
          <asp:Button runat="server" CssClass="cssButtonSemiLong" style="margin-top:5px;margin-bottom:5px" ID="btnValueAddedAddNew" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonAddNewValueAddedService, "Add New Value Added Service")%>' OnClick="btnValueAddedAddNew_Click" CausesValidation="false" />
        </td>
      </tr>
      <tr>
        <td colspan="2">
          <UserDefined:CustomGridview id="gvwValueAdded" runat="server" 
            CellPadding="4"  
            PagerSettings-Position="Top"                   
            GridLines="Both" 
            AllowPaging="False" 
            PageSize="10"
            AllowSorting="false"
            EmptyDataText="There is no record found"                                           
            AutoGenerateColumns="false"                                                                                 
            CssClass="cssGridView" 
            HeaderStyle-CssClass="cssGridViewHeader" 
            RowStyle-CssClass="cssGridViewRow"
            AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
            PagerStyle-CssClass="cssGridPager"
            EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
            OnRowDataBound="gvwValueAdded_RowDataBound"
            RowStyle-VerticalAlign="Top">            
            <Columns>
              <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="200">
                <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ItemMobilePlanValueAddedCode, "Code")%></HeaderTemplate>
                <ItemTemplate><%#Eval("ValueAdded_Desc")%>&nbsp;</ItemTemplate>
                <EditItemTemplate>
                  <asp:DropDownList runat="server" ID="lstCode" DataSourceID="dtsValueAdded" DataTextField="Description" DataValueField="Code" SelectedValue='<%# Eval("ValueAdded_Code") %>' AppendDataBoundItems="true" CssClass="cssDropdownMandatory" Width="200">
                    <asp:ListItem />
                  </asp:DropDownList>                  
                  <asp:RequiredFieldValidator ValidationGroup="detail2" ID="rfvCode" runat="server" ControlToValidate="lstCode" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.ItemMobilePlanValueAddedCodeRequired,"Please select Service information") %>' Display="None"/>
                  <ajaxToolkit:ValidatorCalloutExtender ID="vceCode" runat="Server" TargetControlID="rfvCode" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
                </EditItemTemplate>
              </asp:TemplateField>
              <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="80" ItemStyle-Wrap="false">
                <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ItemMobilePlanValueAddedPeriodStartDate, "Start")%></HeaderTemplate>
                <ItemTemplate><%# Eval("PeriodStart_Date") %></ItemTemplate>
                <EditItemTemplate>
                  <asp:TextBox Width="80px" runat="server" ID="txtStart" Text='<%# Eval("PeriodStart_Date") %>' CssClass="cssTextBoxMandatory" />
                  <ajaxToolkit:CalendarExtender ID="cexStart" runat="server" PopupButtonID="imgStart"
                    TargetControlID="txtStart" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
                  <asp:Image ID="imgStart" ImageUrl="~/images/calendar/calendar.jpg" runat="server" />
                  <asp:RequiredFieldValidator ValidationGroup="detail2" ID="rfvStart" runat="server" ControlToValidate="txtStart" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.ItemMobilePlanValueAddedPeriodStartDateRequired,"Please enter Start information") %>' Display="None"/>
                  <ajaxToolkit:ValidatorCalloutExtender ID="vceRfvStart" runat="Server" TargetControlID="rfvStart" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
                  <asp:CustomValidator ID="cvStart" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.ItemMobilePlanValueAddedInvalidDate,"Invalid date") %>' ClientValidationFunction="ValidateDate" Display= "None" ControlToValidate="txtStart" ValidationGroup="detail2" />
                  <ajaxToolkit:ValidatorCalloutExtender ID="vceStart" runat="Server" TargetControlID="cvStart" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif"  />
                </EditItemTemplate>
              </asp:TemplateField>
              <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="80" ItemStyle-Wrap="false">
                <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ItemMobilePlanValueAddedPeriodEndDate, "End")%></HeaderTemplate>
                <ItemTemplate><%# Eval("PeriodEnd_Date") %></ItemTemplate>
                <EditItemTemplate>
                  <asp:TextBox Width="80px" runat="server" ID="txtEnd" Text='<%# Eval("PeriodEnd_Date") %>' CssClass="cssTextBox" />
                  <ajaxToolkit:CalendarExtender ID="cexEnd" runat="server" PopupButtonID="imgEnd"
                    TargetControlID="txtEnd" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
                  <asp:Image ID="imgEnd" ImageUrl="~/images/calendar/calendar.jpg" runat="server" />
                  <asp:CustomValidator ID="cvEnd" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.ItemMobilePlanValueAddedInvalidDate,"Invalid date") %>' ClientValidationFunction="ValidateDate" Display= "None" ControlToValidate="txtEnd" ValidationGroup="detail2" />
                  <ajaxToolkit:ValidatorCalloutExtender ID="vceEnd" runat="Server" TargetControlID="cvEnd" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif"  />
                  <asp:CustomValidator ID="cvEnd2" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.ItemMobilePlanValueAddedInvalidPeriodEndDate,"End date must be greater than Start date") %>' ClientValidationFunction="ValidateEndDate" Display= "None" ControlToValidate="txtEnd" ValidationGroup="detail2" />
                  <ajaxToolkit:ValidatorCalloutExtender ID="vceEnd2" runat="Server" TargetControlID="cvEnd2" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif"  />
                </EditItemTemplate>
              </asp:TemplateField>
              <asp:TemplateField ItemStyle-Width="10" ItemStyle-Wrap="false">
                <ItemTemplate>
                  <asp:Button runat="server" CssClass="cssButton" ID="btnEdit" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonEdit,"Edit") %>' OnClick="btnValueAddedEdit_Click" CausesValidation="false" />
                  <asp:Button runat="server" CssClass="cssButton" ID="btnDelete" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonDelete,"Delete") %>' OnClick="btnValueAddedDelete_Click" CausesValidation="false" />
                  <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDelete" DisplayModalPopupID="mpeDelete"/>                   
                  <ajaxtoolkit:ModalPopupExtender ID="mpeDelete"  runat="server" TargetControlID="btnDelete" PopupControlID="pnlDelete" 
                    OkControlID="btnDeleteOK" CancelControlID="btnDeleteCancel" 
                    BackgroundCssClass="cssPopupModalBackground" />

                  <asp:Panel ID="pnlDelete" runat="server" CssClass="cssModalPopup" Style="display: none">
                    <table style="width:100%; text-align:left">
                    <tr>
                      <td style="width:50px"><asp:Image runat="server" ID="imgDeleteIcon" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
                      <td><asp:Label runat="server" ID="lblDeleteTitle" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.Confirmation,"Confirmation") %>'/></td>
                    </tr>
                    </table>
                    .............................................................................................................................
                    <br /><br />
                    <center><asp:Literal runat="server" ID="litDeleteConfirmation" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.DeleteConfirmation , "Do you want to delete this record?")%>'/></center>
                    <div style="text-align: center;">
                      <br><br>
                      <asp:Button ID="btnDeleteOK"     runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonOK,"OK") %>' class="cssButton" CausesValidation="false" />
                      <asp:Button ID="btnDeleteCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonCancel,"Cancel") %>' class="cssButton" CausesValidation="false" />
                    </div>
                  </asp:Panel>           
                </ItemTemplate>
                <EditItemTemplate>
                  <asp:Button runat="server" CssClass="cssButton" ID="btnAdd" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonAdd,"Add") %>' OnClick="btnValueAddedAdd_Click" ValidationGroup="detail2"/>
                  <asp:Button runat="server" CssClass="cssButton" ID="btnUpdate" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonUpdate,"Update") %>' OnClick="btnValueAddedUpdate_Click" ValidationGroup="detail2"/>
                  <asp:Button runat="server" CssClass="cssButton" ID="btnCancel" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonCancel,"Cancel") %>' OnClick="btnValueAddedCancel_Click" CausesValidation="false" />                  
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
      <asp:HiddenField ID="txtSysNo"       runat="server" Value='<%# Bind("MobilePlan_SysNo") %>' />
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
      <asp:HiddenField ID="txtSectionID"   runat="server" Value='<%# Bind("Section_ID") %>'/>

      <%-- buttons --%>
     <div class="buttons">
       
          <asp:Label ID="lblPageTitle" runat="server" Text="Item Mobile Phone Information Entry Screen" CssClass="cssScreenTitle"/> 
          <asp:Button ID="btnLockMode" runat="server" Text="Edit Mode" class="cssButtonMid" CommandArgument="View" OnClick="btnLockMode_Click" CausesValidation="false"/>
          <asp:Button ID="btnSave" runat="server" CommandName="Update" Text="Save" class="cssButton"/>
          <asp:Button ID="btnSaveNew" runat="server" CommandName="Update" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew" CssClass ="display:none;"/>
          <asp:Button ID="btnDelete" runat="server" CommandName="Delete" Text="Delete" class="cssButton" CausesValidation="false"/>      
          <asp:Button ID="btnAddNew" runat="server" Text="Add New" class="cssButton" OnClick="btnAddNew_Click" CausesValidation="false" />
          <asp:Button ID="btnAudit" runat="server" Text="Audit" class="cssButton" OnClick="btnAudit_Click" CausesValidation="false" Style="display: none" />
          <asp:Button ID="btnPrint" runat="server" Style="display: none" Text="Print" OnClick="btnPrint_Click" class="cssButton"/>
          <asp:Button ID="btnClose" runat="server" CommandName="Cancel" Text="Close" CausesValidation="False" OnClick="btnClose_Click"  class="cssButton" /> 
       
           </div>
         <br /><br />
      <table>
        <tr>
          <td class="cssLabel">
            <asp:Label ID="lblItem" runat="server" Text="Item" width="250px" />
          </td>
          <td>
            <asp:TextBox ID="txtItem" runat="server" class="cssTextBoxReadOnly" 
              ReadOnly="true" Text="Mobile Plan" Width="200px" />
          </td>
        </tr>
        <tr>
          <td class="cssLabel">
            <asp:Label ID="lblCode" runat="server" Text="Code"/>
          </td>
          <td>
            <asp:TextBox ID="txtCode" runat="server" CssClass="cssTextBoxReadOnly" 
              MaxLength="12" ReadOnly="True" Text='<%# Bind("Item_Code") %>' Width="200px" />
          </td>
        </tr>
        <tr>
          <td class="cssLabel">
            <asp:Label ID="lblCompany" runat="server" Text="Company" />
          </td>
          <td>
            <asp:HiddenField ID="txtlstCompany" runat="server" Value='<%# Bind("OwnedCompany_Code") %>' />
            <asp:DropDownList ID="lstCompany" runat="server" 
              class="cssDropdownMandatory" DataSourceID="dtsOrgStruct" 
              DataTextField="Short_Name" DataValueField="OrgStruct_Code" 
              ondatabound="lst_DataBound" 
              Width="200px" />
            &nbsp;<asp:RequiredFieldValidator ID="rfvCompany" runat="server" 
              ControlToValidate="lstCompany" Display="None" 
              ErrorMessage="Please select Company information" InitialValue="" />
            <ajaxToolkit:ValidatorCalloutExtender ID="rfvCompany_ValidatorCalloutExtender" 
              runat="Server" CloseImageUrl="~/images/icons/iconclose.gif" 
              HighlightCssClass="cssTextBoxError" TargetControlID="rfvCompany" 
              WarningIconImageUrl="~/images/icons/iconwarning.gif" Width="200px" />
          </td>
        </tr>
        <tr>
          <td class="cssLabel">
            <asp:Label ID="lblAccountNo" runat="server" Text="Account No" />
          </td>
          <td>
            <asp:TextBox ID="txtAccountNo" runat="server" class="cssTextBox" 
              CssClass="cssTextBoxMandatory" MaxLength="25" Text='<%# Bind("Account_Number") %>' 
              Width="200px" />
            &nbsp;<asp:RequiredFieldValidator ID="rfvAccountNo" runat="server" 
              ControlToValidate="txtAccountNo" Display="None" 
              ErrorMessage="Please enter Account No information" InitialValue="" />
            <ajaxToolkit:ValidatorCalloutExtender ID="rfvAccountNo_ValidatorCalloutExtender" 
              runat="Server" CloseImageUrl="~/images/icons/iconclose.gif" 
              HighlightCssClass="cssTextBoxError" TargetControlID="rfvAccountNo" 
              WarningIconImageUrl="~/images/icons/iconwarning.gif" Width="200px" />
          </td>
        </tr>
        <tr>
          <td class="cssLabel">
            <asp:Label ID="lblPhoneNo" runat="server" Text="Phone No" />
          </td>
          <td>
            <asp:TextBox ID="txtPhoneNo" runat="server" class="cssTextBoxMandatory" MaxLength="15" 
              Text='<%# Bind("Phone_Number") %>' Width="200px" />
            &nbsp;<asp:RequiredFieldValidator ID="rfvPhoneNo" runat="server" 
              ControlToValidate="txtPhoneNo" Display="None" 
              ErrorMessage="Please enter Phone No information" InitialValue="" />
            <ajaxToolkit:ValidatorCalloutExtender ID="rfvPhoneNo_ValidatorCalloutExtender" 
              runat="Server" CloseImageUrl="~/images/icons/iconclose.gif" 
              HighlightCssClass="cssTextBoxError" TargetControlID="rfvPhoneNo" 
              WarningIconImageUrl="~/images/icons/iconwarning.gif" Width="200px" />
           <asp:RegularExpressionValidator ID="revPhoneNo" runat="server" 
            ControlToValidate="txtPhoneNo" Display="None" ValidationExpression="^[+0-9]{0,1}[0-9]{8,20}"
            ErrorMessage="Please enter a valid number" InitialValue="" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vcePhoneNo" 
            runat="Server" CloseImageUrl="~/images/icons/iconclose.gif" 
            HighlightCssClass="cssTextBoxError" TargetControlID="revPhoneNo" 
            WarningIconImageUrl="~/images/icons/iconwarning.gif" Width="200px" />
          </td>
        </tr>
        <tr>
          <td class="cssLabel">
            <asp:Label ID="lblProvider" runat="server" Text="Provider" />
          </td>
          <td>
            <asp:HiddenField ID="txtlstProvider" runat="server" Value='<%# Bind("ItemMobileProvider_Code") %>' />            
            <asp:DropDownList ID="lstProvider" runat="server" class="cssDropdownMandatory" 
              DataSourceID="dtsMobileProvider" DataTextField="Description" DataValueField="Code" 
              ondatabound="lst_DataBound"
              Width="200px" />
            <asp:RequiredFieldValidator ID="rfvProvider" runat="server" 
              ControlToValidate="lstProvider" Display="None" 
              ErrorMessage="Please select Provider information" InitialValue="" />
            <ajaxToolkit:ValidatorCalloutExtender ID="rfvProvider_ValidatorCalloutExtender" runat="Server" 
              CloseImageUrl="~/images/icons/iconclose.gif" 
              HighlightCssClass="cssTextBoxError" TargetControlID="rfvProvider" 
              WarningIconImageUrl="~/images/icons/iconwarning.gif" Width="200px" />
          </td>
        </tr>
        <tr>
          <td class="cssLabel">
            <asp:Label ID="lblStatus" runat="server" Text="Status" />
          </td>
          <td>
            <asp:HiddenField ID="txtlstStatus" runat="server" Value='<%# Bind("Status") %>' />                        
            <asp:DropDownList ID="lstStatus" runat="server" class="cssDropdownMandatory" 
              DataSourceID="dtsItemStatus" DataTextField="Description" DataValueField="Code" 
              ondatabound="lst_DataBound"
              Width="200px" />
            &nbsp;<asp:RequiredFieldValidator ID="rfvStatus" runat="server" 
              ControlToValidate="lstStatus" Display="None" 
              ErrorMessage="Please select Status information" InitialValue="" />
            <ajaxToolkit:ValidatorCalloutExtender ID="rfvStatus_ValidatorCalloutExtender" runat="Server" 
              CloseImageUrl="~/images/icons/iconclose.gif" 
              HighlightCssClass="cssTextBoxError" TargetControlID="rfvStatus" 
              WarningIconImageUrl="~/images/icons/iconwarning.gif" Width="200px" />
          </td>
        </tr>
      </table>

      <%-- Item Mobile Plan Detail --%>
      <table width="100%">
      <tr>
        <td>
          <asp:Label runat="server" ID="lblPlan" style="font-weight:bold" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ItemMobilePlanDetail,"Plan Detail") %>' />
        </td>
        <td align="right">
          <asp:Button runat="server" CssClass="cssButtonSemiLong" style="margin-bottom:5px" ID="btnDetailAddNew" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonAddNewPlanDetail, "Add New Plan Detail")%>' OnClick="btnDetailAddNew_Click" CausesValidation="false" />
        </td>
      </tr>
      <tr>
        <td colspan="2">
          <asp:UpdatePanel runat="server" ID="updDetail">
            <ContentTemplate>
              <UserDefined:CustomGridview id="gvwDetail" runat="server" 
                CellPadding="4"  
                PagerSettings-Position="Top"                   
                GridLines="Both" 
                AllowPaging="False" 
                PageSize="10"
                AllowSorting="false"
                EmptyDataText='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.GridNoRecord, "There is no record found")%>'                                           
                AutoGenerateColumns="false"                                                                                 
                CssClass="cssGridView" 
                HeaderStyle-CssClass="cssGridViewHeader" 
                RowStyle-CssClass="cssGridViewRow"
                AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                PagerStyle-CssClass="cssGridPager"
                EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                OnRowDataBound="gvwDetail_RowDataBound"
                RowStyle-VerticalAlign="Top">            
                <Columns>
                  <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="50">
                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ItemMobilePlanDetailContractStatus,"Contract") %></HeaderTemplate>
                    <ItemTemplate><%# Eval("Contract_Status_Desc") %>&nbsp;</ItemTemplate>
                    <EditItemTemplate>
                      <%# Eval("Contract_Status_Desc") %>&nbsp;
                      <%-- <asp:DropDownList runat="server" ID="lstContract" DataSourceID="dtsYesNo" DataTextField="Description" DataValueField="Code" SelectedValue='<%# Eval("Contract_Status") %>' AppendDataBoundItems="true" CssClass="cssDropdownMandatory">
                        <asp:ListItem />
                      </asp:DropDownList>                  
                      <asp:RequiredFieldValidator ValidationGroup="detail" ID="rfvContract" runat="server" ControlToValidate="lstContract" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.ItemMobilePlanDetailContractStatusRequired,"Please select Contract information") %>' Display="None"/>
                      <ajaxToolkit:ValidatorCalloutExtender ID="vceContract" runat="Server" TargetControlID="rfvContract" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
                      --%>
                    </EditItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="170">
                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ItemMobilePlanDetailPlanDescription,"Services") %></HeaderTemplate>
                    <ItemTemplate><pre style="width:170px;max-height:100px;margin:0;padding:0;overflow:auto;"><%#HttpUtility.HtmlEncode(Eval("Plan_Description"))%></pre></ItemTemplate>                  
                    <EditItemTemplate>
                      <asp:TextBox runat="server" MaxLength="2000" Height="100px" width="170px"  ID="txtPlan" Text='<%# Eval("Plan_Description") %>' TextMode="MultiLine" CssClass="cssTextBoxMandatory" />
                      <asp:RequiredFieldValidator ValidationGroup="detail" ID="rfvPlan" runat="server" ControlToValidate="txtPlan" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.ItemMobilePlanDetailPlanDescriptionRequired,"Please enter Services information") %>' Display="None"/>
                      <ajaxToolkit:ValidatorCalloutExtender ID="vcePlan" runat="Server" TargetControlID="rfvPlan" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
                      <asp:RegularExpressionValidator ID="revPlan" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.ItemMobilePlanDetailPlanDescriptionMaxChars, "Please enter text not more than 2000 characters.")%>' Display= "None" ControlToValidate="txtPlan" ValidationExpression="^[\s\S]{0,2000}$" ValidationGroup="detail" />
                      <ajaxToolkit:ValidatorCalloutExtender ID="vcePlan2" runat="Server" TargetControlID="revPlan" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif"  />            
                    </EditItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="80" ItemStyle-Wrap="false">
                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ItemMobilePlanDetailPeriodStartDate,"Start") %></HeaderTemplate>
                    <ItemTemplate><%# Eval("PeriodStart_Date") %></ItemTemplate>
                    <EditItemTemplate>
                      <asp:TextBox Width="80px" runat="server" ID="txtStart" Text='<%# Eval("PeriodStart_Date") %>' CssClass="cssTextBoxMandatory" />
                      <ajaxToolkit:CalendarExtender ID="cexStart" runat="server" PopupButtonID="imgStart"
                        TargetControlID="txtStart" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
                      <asp:Image ID="imgStart" ImageUrl="~/images/calendar/calendar.jpg" runat="server" />
                      <asp:RequiredFieldValidator ValidationGroup="detail" ID="rfvStart" runat="server" ControlToValidate="txtStart" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.ItemMobilePlanDetailPeriodStartDateRequired,"Please enter Start information") %>' Display="None"/>
                      <ajaxToolkit:ValidatorCalloutExtender ID="vceRfvStart" runat="Server" TargetControlID="rfvStart" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
                      <asp:CustomValidator ID="cvStart" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.ItemMobilePlanDetailInvalidDate,"Invalid date") %>' ClientValidationFunction="ValidateDate" Display= "None" ControlToValidate="txtStart" ValidationGroup="detail" />
                      <ajaxToolkit:ValidatorCalloutExtender ID="vceStart" runat="Server" TargetControlID="cvStart" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif"  />
                    </EditItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="80" ItemStyle-Wrap="false">
                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ItemMobilePlanDetailPeriodEndDate,"End") %></HeaderTemplate>
                    <ItemTemplate><%# Eval("PeriodEnd_Date") %></ItemTemplate>
                    <EditItemTemplate>
                      <asp:TextBox Width="80px" runat="server" ID="txtEnd" Text='<%# Eval("PeriodEnd_Date") %>' CssClass="cssTextBox" />
                      <ajaxToolkit:CalendarExtender ID="cexEnd" runat="server" PopupButtonID="imgEnd"
                        TargetControlID="txtEnd" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
                      <asp:Image ID="imgEnd" ImageUrl="~/images/calendar/calendar.jpg" runat="server" />
                      <asp:CustomValidator ID="cvEnd" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.ItemMobilePlanDetailInvalidDate,"Invalid date") %>' ClientValidationFunction="ValidateDate" Display= "None" ControlToValidate="txtEnd" ValidationGroup="detail" />
                      <ajaxToolkit:ValidatorCalloutExtender ID="vceEnd" runat="Server" TargetControlID="cvEnd" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif"  />
                      <asp:CustomValidator ID="cvEnd2" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.ItemMobilePlanDetailInvalidPeriodEndDate,"End date must be greater than Start date") %>' ClientValidationFunction="ValidateEndDate" Display= "None" ControlToValidate="txtEnd" ValidationGroup="detail" />
                      <ajaxToolkit:ValidatorCalloutExtender ID="vceEnd2" runat="Server" TargetControlID="cvEnd2" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif"  />
                    </EditItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="80" ItemStyle-Wrap="false">
                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ItemMobilePlanDetailRecontractEligibilityDate, "Recontract Date")%></HeaderTemplate>
                    <ItemTemplate><%# Eval("RecontractEligibility_Date") %></ItemTemplate>
                    <EditItemTemplate>
                      <asp:TextBox Width="80px" runat="server" ID="txtRecontract" Text='<%# Eval("RecontractEligibility_Date") %>' CssClass="cssTextBox" />
                      <ajaxToolkit:CalendarExtender ID="cexRecontract" runat="server" PopupButtonID="imgRecontract"
                        TargetControlID="txtRecontract" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
                      <asp:Image ID="imgRecontract" ImageUrl="~/images/calendar/calendar.jpg" runat="server" />
                      <asp:CustomValidator ID="cvRecontract" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.ItemMobilePlanDetailInvalidDate,"Invalid date") %>' ClientValidationFunction="ValidateDate" Display= "None" ControlToValidate="txtRecontract" ValidationGroup="detail" />
                      <ajaxToolkit:ValidatorCalloutExtender ID="vceRecontract" runat="Server" TargetControlID="cvRecontract" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif"  />
                      <asp:CustomValidator ID="cvRecontract2" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.ItemMobilePlanDetailInvalidRecontractEligibilityDate,"Recontract date must be greater than Start date") %>' ClientValidationFunction="ValidateRecontractDate" Display= "None" ControlToValidate="txtRecontract" ValidationGroup="detail" />
                      <ajaxToolkit:ValidatorCalloutExtender ID="vceRecontract2" runat="Server" TargetControlID="cvRecontract2" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif"  />
                    </EditItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="80">
                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ItemMobilePlanDetailStatus,"Status") %></HeaderTemplate>
                    <ItemTemplate><%# Eval("Status_Desc") %></ItemTemplate>
                    <EditItemTemplate>
                      <asp:HiddenField runat="server" ID="txtlstDetailStatus" Value='<%# Eval("Status") %>'  />
                      <asp:DropDownList OnDataBound="lst_DataBound" runat="server" ID="lstDetailStatus" DataSourceID="dtsDetailStatus" DataTextField="Description" DataValueField="Code" AppendDataBoundItems="true" CssClass="cssDropdownMandatory">
                      </asp:DropDownList>                  
                      <asp:RequiredFieldValidator ValidationGroup="detail" ID="rfvStatus" runat="server" ControlToValidate="lstDetailStatus" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.ItemMobilePlanDetailStatusRequired,"Please select Status information") %>' Display="None"/>
                      <ajaxToolkit:ValidatorCalloutExtender ID="vceStatus" runat="Server" TargetControlID="rfvStatus" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
                    </EditItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="80">
                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ItemMobilePlanDetailSimCardNumber, "SIM Card No")%></HeaderTemplate>
                    <ItemTemplate><%#HttpUtility.HtmlEncode(Eval("SimCard_Number"))%></ItemTemplate>
                    <EditItemTemplate>
                      <asp:TextBox Width="80px" runat="server" MaxLength="20" ID="txtSIM" Text='<%# Eval("SimCard_Number") %>' CssClass="cssTextBox" />
                    </EditItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="80">
                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ItemMobilePlanDetailComeWithMobilePhone, "Has Phone")%></HeaderTemplate>
                    <ItemTemplate><%#Eval("ComeWithMobilePhone_Desc")%></ItemTemplate>
                    <EditItemTemplate>
                      <asp:DropDownList runat="server" ID="lstPhone" DataSourceID="dtsYesNo" DataTextField="Description" DataValueField="Code" SelectedValue='<%# Eval("ComeWithMobilePhone") %>' AppendDataBoundItems="true" CssClass="cssDropdown">
                        <asp:ListItem />
                      </asp:DropDownList>                  
                    </EditItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField ItemStyle-HorizontalAlign="Left" Visible="false" ItemStyle-Width="80"> 
                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ItemMobilePlanDetailMobilePhoneIssued, "Phone Issued")%></HeaderTemplate>
                    <ItemTemplate><%#Eval("MobilePhoneIssued_Desc")%></ItemTemplate>
                    <EditItemTemplate>
                      <asp:DropDownList runat="server" ID="lstIssued" DataSourceID="dtsYesNo" DataTextField="Description" DataValueField="Code" SelectedValue='<%# Eval("MobilePhoneIssued") %>' AppendDataBoundItems="true" CssClass="cssDropdown">
                        <asp:ListItem />
                      </asp:DropDownList>                  
                    </EditItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="170"> 
                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ItemMobilePlanDetailRemark, "Remark")%></HeaderTemplate>
                    <ItemTemplate><pre style="width:170px;max-height:100px;margin:0;padding:0;overflow:auto;"><%#HttpUtility.HtmlEncode(Eval("Remark"))%></pre></ItemTemplate>
                    <EditItemTemplate>
                      <asp:TextBox MaxLength="2000" Width="170px" Height="100px" runat="server" ID="txtRemark" TextMode="MultiLine" Text='<%# Eval("Remark") %>' CssClass="cssTextBox" />
                      <asp:RegularExpressionValidator ID="revRemark" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.ItemMobilePlanDetailRemarkMaxChars, "Please enter text not more than 2000 characters.")%>' Display= "None" ControlToValidate="txtRemark" ValidationExpression="^[\s\S]{0,2000}$" ValidationGroup="detail" />
                      <ajaxToolkit:ValidatorCalloutExtender ID="vceRemark" runat="Server" TargetControlID="revRemark" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif"  />            
                    </EditItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField ItemStyle-Width="10" ItemStyle-Wrap="false">
                    <ItemTemplate>
                      <asp:Button runat="server" CssClass="cssButton" ID="btnEdit" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonEdit,"Edit") %>' OnClick="btnDetailEdit_Click" CausesValidation="false" />
                      <asp:Button runat="server" CssClass="cssButton" ID="btnDelete" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonDelete,"Delete") %>' OnClick="btnDetailDelete_Click" CausesValidation="false" />
                      <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDelete" DisplayModalPopupID="mpeDelete"/>                   
                      <ajaxtoolkit:ModalPopupExtender ID="mpeDelete"  runat="server" TargetControlID="btnDelete" PopupControlID="pnlDelete" 
                        OkControlID="btnDeleteOK" CancelControlID="btnDeleteCancel" 
                        BackgroundCssClass="cssPopupModalBackground" />

                      <asp:Panel ID="pnlDelete" runat="server" CssClass="cssModalPopup" Style="display: none">
                        <table style="width:100%; text-align:left">
                        <tr>
                          <td style="width:50px"><asp:Image runat="server" ID="imgDeleteIcon" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
                          <td><asp:Label runat="server" ID="lblDeleteTitle" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.Confirmation,"Confirmation") %>'/></td>
                        </tr>
                        </table>
                        .............................................................................................................................
                        <br /><br />
                        <center><asp:Literal runat="server" ID="litDeleteConfirmation" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.DeleteConfirmation , "Do you want to delete this record?")%>'/></center>
                        <div style="text-align: center;">
                          <br><br>
                          <asp:Button ID="btnDeleteOK"     runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonOK,"OK") %>' class="cssButton" CausesValidation="false" />
                          <asp:Button ID="btnDeleteCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonCancel,"Cancel") %>' class="cssButton" CausesValidation="false" />
                        </div>
                      </asp:Panel>           
                    </ItemTemplate>
                    <EditItemTemplate>
                      <asp:Button runat="server" CssClass="cssButton" ID="btnAdd" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonAdd,"Add") %>' OnClick="btnDetailAdd_Click" ValidationGroup="detail"/>
                      <asp:Button runat="server" CssClass="cssButton" ID="btnUpdate" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonUpdate,"Update") %>' OnClick="btnDetailUpdate_Click" ValidationGroup="detail"/>
                      <asp:Button runat="server" CssClass="cssButton" ID="btnCancel" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonCancel,"Cancel") %>' OnClick="btnDetailCancel_Click" CausesValidation="false" />                  
                    </EditItemTemplate>
                  </asp:TemplateField>
                </Columns>  
              </UserDefined:CustomGridview> 
            </ContentTemplate>
          </asp:UpdatePanel>

        </td>        
      </tr>    
      </table>
                             
      <%-- Item Mobile Plan Value Added --%>
      <table width="50%">
      <tr>
        <td>
          <asp:Label runat="server" ID="lblValueAdded" style="font-weight:bold" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ItemMobilePlanValueadded,"Value Added Service") %>' />
        </td>
        <td align="right">
          <asp:Button runat="server" CssClass="cssButtonSemiLong" style="margin-top:5px;margin-bottom:5px" ID="btnValueAddedAddNew" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonAddNewValueAddedService, "Add New Value Added Service")%>' OnClick="btnValueAddedAddNew_Click" CausesValidation="false" />
        </td>
      </tr>
      <tr>
        <td colspan="2">
          <asp:UpdatePanel runat="server" ID="updValueAdded">
            <ContentTemplate>
              <UserDefined:CustomGridview id="gvwValueAdded" runat="server" 
                CellPadding="4"  
                PagerSettings-Position="Top"                   
                GridLines="Both" 
                AllowPaging="False" 
                PageSize="10"
                AllowSorting="false"
                EmptyDataText='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.GridNoRecord, "There is no record found")%>'                                           
                AutoGenerateColumns="false"                                                                                 
                CssClass="cssGridView" 
                HeaderStyle-CssClass="cssGridViewHeader" 
                RowStyle-CssClass="cssGridViewRow"
                AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                PagerStyle-CssClass="cssGridPager"
                EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                OnRowDataBound="gvwValueAdded_RowDataBound"
                RowStyle-VerticalAlign="Top">            
                <Columns>
                  <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="200">
                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ItemMobilePlanValueAddedCode, "Code")%></HeaderTemplate>
                    <ItemTemplate><%#Eval("ValueAdded_Desc")%>&nbsp;</ItemTemplate>
                    <EditItemTemplate>
                      <asp:HiddenField runat="server" ID="txtlstCode" Value='<%# Eval("ValueAdded_Code") %>'  />
                      <asp:DropDownList runat="server" ID="lstCode" OnDataBound="lst_DataBound" DataSourceID="dtsValueAdded" DataTextField="Description" DataValueField="Code" AppendDataBoundItems="true" CssClass="cssDropdownMandatory" Width="200">
                      </asp:DropDownList>                  
                      <asp:RequiredFieldValidator ValidationGroup="detail2" ID="rfvCode" runat="server" ControlToValidate="lstCode" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.ItemMobilePlanValueAddedCodeRequired,"Please select Service information") %>' Display="None"/>
                      <ajaxToolkit:ValidatorCalloutExtender ID="vceCode" runat="Server" TargetControlID="rfvCode" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
                    </EditItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="80" ItemStyle-Wrap="false">
                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ItemMobilePlanValueAddedPeriodStartDate, "Start")%></HeaderTemplate>
                    <ItemTemplate><%# Eval("PeriodStart_Date") %></ItemTemplate>
                    <EditItemTemplate>
                      <asp:TextBox Width="80px" runat="server" ID="txtStart" Text='<%# Eval("PeriodStart_Date") %>' CssClass="cssTextBoxMandatory" />
                      <ajaxToolkit:CalendarExtender ID="cexStart" runat="server" PopupButtonID="imgStart"
                        TargetControlID="txtStart" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
                      <asp:Image ID="imgStart" ImageUrl="~/images/calendar/calendar.jpg" runat="server" />
                      <asp:RequiredFieldValidator ValidationGroup="detail2" ID="rfvStart" runat="server" ControlToValidate="txtStart" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.ItemMobilePlanValueAddedPeriodStartDateRequired,"Please enter Start information") %>' Display="None"/>
                      <ajaxToolkit:ValidatorCalloutExtender ID="vceRfvStart" runat="Server" TargetControlID="rfvStart" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
                      <asp:CustomValidator ID="cvStart" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.ItemMobilePlanValueAddedInvalidDate,"Invalid date") %>' ClientValidationFunction="ValidateDate" Display= "None" ControlToValidate="txtStart" ValidationGroup="detail2" />
                      <ajaxToolkit:ValidatorCalloutExtender ID="vceStart" runat="Server" TargetControlID="cvStart" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif"  />
                    </EditItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="80" ItemStyle-Wrap="false">
                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ItemMobilePlanValueAddedPeriodEndDate, "End")%></HeaderTemplate>
                    <ItemTemplate><%# Eval("PeriodEnd_Date") %></ItemTemplate>
                    <EditItemTemplate>
                      <asp:TextBox Width="80px" runat="server" ID="txtEnd" Text='<%# Eval("PeriodEnd_Date") %>' CssClass="cssTextBox" />
                      <ajaxToolkit:CalendarExtender ID="cexEnd" runat="server" PopupButtonID="imgEnd"
                        TargetControlID="txtEnd" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
                      <asp:Image ID="imgEnd" ImageUrl="~/images/calendar/calendar.jpg" runat="server" />
                      <asp:CustomValidator ID="cvEnd" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.ItemMobilePlanValueAddedInvalidDate,"Invalid date") %>' ClientValidationFunction="ValidateDate" Display= "None" ControlToValidate="txtEnd" ValidationGroup="detail2" />
                      <ajaxToolkit:ValidatorCalloutExtender ID="vceEnd" runat="Server" TargetControlID="cvEnd" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif"  />
                      <asp:CustomValidator ID="cvEnd2" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.ItemMobilePlanValueAddedInvalidPeriodEndDate,"End date must be greater than Start date") %>' ClientValidationFunction="ValidateEndDate" Display= "None" ControlToValidate="txtEnd" ValidationGroup="detail2" />
                      <ajaxToolkit:ValidatorCalloutExtender ID="vceEnd2" runat="Server" TargetControlID="cvEnd2" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif"  />
                    </EditItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField ItemStyle-Width="10" ItemStyle-Wrap="false">
                    <ItemTemplate>
                      <asp:Button runat="server" CssClass="cssButton" ID="btnEdit" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonEdit,"Edit") %>' OnClick="btnValueAddedEdit_Click" CausesValidation="false" />
                      <asp:Button runat="server" CssClass="cssButton" ID="btnDelete" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonDelete,"Delete") %>' OnClick="btnValueAddedDelete_Click" CausesValidation="false" />
                      <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDelete" DisplayModalPopupID="mpeDelete"/>                   
                      <ajaxtoolkit:ModalPopupExtender ID="mpeDelete"  runat="server" TargetControlID="btnDelete" PopupControlID="pnlDelete" 
                        OkControlID="btnDeleteOK" CancelControlID="btnDeleteCancel" 
                        BackgroundCssClass="cssPopupModalBackground" />

                      <asp:Panel ID="pnlDelete" runat="server" CssClass="cssModalPopup" Style="display: none">
                        <table style="width:100%; text-align:left">
                        <tr>
                          <td style="width:50px"><asp:Image runat="server" ID="imgDeleteIcon" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
                          <td><asp:Label runat="server" ID="lblDeleteTitle" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.Confirmation,"Confirmation") %>'/></td>
                        </tr>
                        </table>
                        .............................................................................................................................
                        <br /><br />
                        <center><asp:Literal runat="server" ID="litDeleteConfirmation" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.DeleteConfirmation , "Do you want to delete this record?")%>'/></center>
                        <div style="text-align: center;">
                          <br><br>
                          <asp:Button ID="btnDeleteOK"     runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonOK,"OK") %>' class="cssButton" CausesValidation="false" />
                          <asp:Button ID="btnDeleteCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonCancel,"Cancel") %>' class="cssButton" CausesValidation="false" />
                        </div>
                      </asp:Panel>           
                    </ItemTemplate>
                    <EditItemTemplate>
                      <asp:Button runat="server" CssClass="cssButton" ID="btnAdd" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonAdd,"Add") %>' OnClick="btnValueAddedAdd_Click" ValidationGroup="detail2"/>
                      <asp:Button runat="server" CssClass="cssButton" ID="btnUpdate" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonUpdate,"Update") %>' OnClick="btnValueAddedUpdate_Click" ValidationGroup="detail2"/>
                      <asp:Button runat="server" CssClass="cssButton" ID="btnCancel" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonCancel,"Cancel") %>' OnClick="btnValueAddedCancel_Click" CausesValidation="false" />                  
                    </EditItemTemplate>
                  </asp:TemplateField>
                </Columns>  
              </UserDefined:CustomGridview> 
            </ContentTemplate>
          </asp:UpdatePanel>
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
          <ajaxtoolkit:ModalPopupExtender ID="mpeDelete"  runat="server" TargetControlID="btnDelete" PopupControlID="pnlDelete" 
            OkControlID="btnDeleteOK" CancelControlID="btnDeleteCancel" 
            BackgroundCssClass="cssPopupModalBackground" />

          <asp:Panel ID="pnlDelete" runat="server" CssClass="cssModalPopup" Style="display: none">
            <table style="width:100%; text-align:left">
            <tr>
              <td style="width:50px"><asp:Image runat="server" ID="imgDeleteIcon" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
              <td><asp:Label runat="server" ID="lblDeleteTitle" Text="Confirmation"/></td>
            </tr>
            </table>
            .............................................................................................................................
            <br /><br />
            <center><asp:Literal runat="server" ID="litDeleteConfirmation" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.DeleteConfirmation , "Do you want to delete this record?")%>'/></center>
            <div style="text-align: center;">
              <br><br>
              <asp:Button ID="btnDeleteOK"     runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonDelete, "Delete")%>' class="cssButton" CausesValidation="false" />
              <asp:Button ID="btnDeleteCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonCancel ,"Cancel") %>' class="cssButton" CausesValidation="false" />
            </div>
          </asp:Panel>                  
          
          <%-- Recontract --%>
          <asp:Button runat="server" ID="btnPopupRecontract" style="display: none" />
          <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmRecontract" runat="server" TargetControlID="btnPopupRecontract" DisplayModalPopupID="mpeConfirmRecontract"/>                   
          <ajaxtoolkit:ModalPopupExtender ID="mpeConfirmRecontract"  runat="server" TargetControlID="btnPopupRecontract" PopupControlID="pnlRecontractPhone" 
           CancelControlID="btnPopupRecontract"
            BackgroundCssClass="cssPopupModalBackground" />
           <asp:Panel ID="pnlRecontractPhone" runat="server" CssClass="cssModalPopup" Style="display: none">
            <table style="width:100%; text-align:left">
            <tr>
              <td style="width:50px"><asp:Image runat="server" ID="Image1" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
              <td><asp:Label runat="server" ID="lblRecontractTitle" Text="Confirmation"/></td>
            </tr>
            </table>
            .............................................................................................................................
            <br /><br />
            <center><asp:Literal runat="server" ID="LitRecontract" Text="This plan comes with free phone. Do you want to process the free phone?"/></center>
            <br> 
            <center>
                <asp:Literal runat="server" ID="Literal1" Text="Choose existing Phone to be returned:"/>
                <asp:DropDownList runat="server" ID="lstPhone"  DataSourceID="dtsPhoneList" DataTextField="Description" DataValueField="Code"  CssClass="cssDropdown" Width="200" ondatabound="lst_DataBound"  />

            </center>
             <div style="text-align: center;"> 
              <br><br> 
              <asp:Button ID="btnRecontractOK"     runat="server" Text="OK" class="cssButton" CausesValidation="false" OnClick ="btnRecontractOK_Click"/>
              <asp:Button ID="btnRecontractCancel" runat="server" Text="Close" class="cssButton" CausesValidation="false" OnClick ="btnRecontractCancel_Click"/>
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

    function ValidateRecontractDate(sender, args) {
      var txt1 = document.getElementById(sender.controltovalidate.replace("txtRecontract", "txtStart"));
      var txt2 = document.getElementById(sender.controltovalidate);
      args.IsValid = (CompareDate(txt1.value, txt2.value) < 0);
    }
  </script>
</asp:Content>
