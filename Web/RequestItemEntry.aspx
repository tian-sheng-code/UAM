<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="RequestItemEntry.aspx.vb" Inherits="RequestItemEntry" ValidateRequest="false" %>

<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/TextboxPopup.ascx" TagName="GridPopup" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/ItemRequestBankToken.ascx" TagName="ItemRequestBankToken" TagPrefix="UserDefined" %>
<%--<%@ Register Src="~/controls/ItemRequestSubscription.ascx"        TagName="ItemRequestSubscription"        TagPrefix="UserDefined" %>--%>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/RequestStatus.ascx" TagPrefix="UserDefined" TagName="RequestStatus" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" ScriptMode="Release" />


    <%-- select, insert, delete, update Employee --%>
    <asp:ObjectDataSource ID="dtsRequestItem" runat="server" DataObjectTypeName="RequestItem" TypeName="RequestItemManager"
        SelectMethod="GetRequestItem"
        InsertMethod="InsertUpdateRequestItem"
        UpdateMethod="InsertUpdateRequestItem"
        DeleteMethod="DeleteRequestItem">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrRequestSysNo" QueryStringField="id" Type="String" />
            <asp:Parameter Name="rObjMessage" Direction="ReturnValue" Type="Object" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:ObjectDataSource ID="dtsItemCategoryList" runat="server" SelectMethod="GetItemCategoriesForRequest" DataObjectTypeName="Item" TypeName="ItemManager" SortParameterName="rStrSort">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrItemProviderCode" DefaultValue="ITHD" Type="String" />
            <asp:QueryStringParameter Name="rStrItemColumnCode" DefaultValue="L" Type="String" />
            <asp:QueryStringParameter Name="rBlnIsNewRequest" DefaultValue="true" Type="Boolean" />
            <asp:QueryStringParameter Name="rStrRequestSysNo" QueryStringField="id" Type="String" />
            <asp:Parameter Name="rObjMessage" Direction="ReturnValue" Type="Object" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:ObjectDataSource ID="dtsRequestItemDetail" runat="server" SelectMethod="GetRequestItemDetails" DataObjectTypeName="RequestItem" TypeName="RequestItemManager" SortParameterName="rStrSort">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrRequestSysNo" QueryStringField="id" Type="String" />
            <asp:QueryStringParameter Name="rStrItemProviderCode" DefaultValue="ITHD" Type="String" />
            <asp:QueryStringParameter Name="rStrItemCategoryCode" DefaultValue="ITSTDSW" Type="String" />
            <asp:QueryStringParameter Name="rStrItemColumnCode" DefaultValue="L" Type="String" />
            <asp:Parameter Name="rObjMessage" Direction="ReturnValue" Type="Object" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:ObjectDataSource ID="dtsCustomDropDownListCompany" runat="server" SelectMethod="GetItemValueDropDownList" DataObjectTypeName="Item" TypeName="ItemManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrItemCode" DefaultValue="CSBNKTOK" Type="String" />
            <asp:QueryStringParameter Name="rStrCustomCode" DefaultValue="COMPANY" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:ObjectDataSource ID="dtsCustomDropDownListBank" runat="server" SelectMethod="GetItemValueDropDownList" DataObjectTypeName="Item" TypeName="ItemManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrItemCode" DefaultValue="CSBNKTOK" Type="String" />
            <asp:QueryStringParameter Name="rStrCustomCode" DefaultValue="BANK" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:ObjectDataSource ID="dtsCustomDropDownListRights" runat="server" SelectMethod="GetItemValueDropDownList" DataObjectTypeName="Item" TypeName="ItemManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrItemCode" DefaultValue="CSBNKTOK" Type="String" />
            <asp:QueryStringParameter Name="rStrCustomCode" DefaultValue="RIGHTS" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:ObjectDataSource ID="dtsCustomDropDownListLocation" runat="server" SelectMethod="GetItemValueDropDownList" DataObjectTypeName="Item" TypeName="ItemManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrItemCode" DefaultValue="CABKEY" Type="String" />
            <asp:QueryStringParameter Name="rStrCustomCode" DefaultValue="LOC" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:ObjectDataSource ID="dtsCustomDropDownListType" runat="server" SelectMethod="GetItemValueDropDownList" DataObjectTypeName="Item" TypeName="ItemManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrItemCode" DefaultValue="CABKEY" Type="String" />
            <asp:QueryStringParameter Name="rStrCustomCode" DefaultValue="TYPE" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:ObjectDataSource ID="dtsCustomDropDownListName" runat="server" SelectMethod="GetItemValueDropDownList" DataObjectTypeName="Item" TypeName="ItemManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrItemCode" DefaultValue="CABKEY" Type="String" />
            <asp:QueryStringParameter Name="rStrCustomCode" DefaultValue="NAME" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:ObjectDataSource ID="dtsCustomDropDownList" runat="server" SelectMethod="GetItemCustomDropDownList" TypeName="ItemManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrCustomCodeSelection" DefaultValue="COMPANY" Type="String" />
            <asp:QueryStringParameter Name="rStrCustomCodeFilter1" DefaultValue="____" Type="String" />
            <asp:QueryStringParameter Name="rStrCustomValueFilter1" DefaultValue="____" Type="String" />
            <asp:QueryStringParameter Name="rStrCustomCodeFilter2" DefaultValue="____" Type="String" />
            <asp:QueryStringParameter Name="rStrCustomValueFilter2" DefaultValue="____" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:ObjectDataSource ID="dtsRequestTypeList" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSREQUESTCATEGORY" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%--<asp:ObjectDataSource ID="dtsExistingBankToken" runat="server" TypeName="ItemBankTokenManager" DataObjectTypeName="RequestItem" SelectMethod="GetItemBankTokenListByEmployee" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:ControlParameter ControlID="txtEmployeeID"   Name="rStrEmpID"   Type="String" />
      <asp:Parameter                                    Name="rObjMessage"  Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>--%>

    <asp:ObjectDataSource ID="dtsMasterBankTokenBank" runat="server" SelectMethod="GetBankTokenBankList" TypeName="RequestItemManager">
        <SelectParameters>
            <asp:ControlParameter ControlID="txtBankTokenSearchCompany" Name="rStrOrgStructCode" DefaultValue="" Type="String" PropertyName="Value" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:ObjectDataSource ID="dtsMasterBankTokenCompany" runat="server" SelectMethod="GetOrgStructListWithFilter" TypeName="OrgStructManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="IsEmployeeCompany" DefaultValue="false" Type="Boolean" />
            <asp:QueryStringParameter Name="IsBankTokenCompany" DefaultValue="true" Type="Boolean" />
            <asp:QueryStringParameter Name="IsLocalOperationCompany" DefaultValue="false" Type="Boolean" />
            <asp:QueryStringParameter Name="rStrBankCode" DefaultValue="" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%--<asp:ControlParameter     ControlID="txtBankTokenSearchBank"         Name="rStrBankCode"     DefaultValue=""     Type="String" PropertyName="Value" />--%>

    <asp:ObjectDataSource ID="dtsMasterBankTokenGroup" runat="server" SelectMethod="GetMasterBankTokenEntityGroupList" TypeName="MasterBankTokenEntityGroupManager" SortParameterName="rStrSort">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrGroupCode" DefaultValue="" Type="String" />
            <asp:QueryStringParameter Name="rStrGroupDescription" DefaultValue="" Type="String" />
            <asp:QueryStringParameter Name="rStrBankCode" DefaultValue="" Type="String" />
            <asp:QueryStringParameter Name="rStrLocationCode" DefaultValue="" Type="String" />
            <asp:QueryStringParameter Name="rStrOrgStructCode" DefaultValue="" Type="String" />
            <asp:QueryStringParameter Name="rStrStatus" DefaultValue="A" Type="String" />
            <asp:Parameter Name="rObjMessage" Direction="ReturnValue" Type="Object" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:ObjectDataSource ID="dtsMasterBankTokenAccessRight" runat="server" SelectMethod="GetMasterListActive" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSBANKTOKENACCESSRIGHT" Type="String" />
            <asp:Parameter Name="rStrCultureCode" DefaultValue='<%= GeneralManager.GetUserCulture() %>' Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:HiddenField ID="txtBankTokenSearchCompany" runat="server" />
    <asp:HiddenField ID="txtBankTokenSearchBank" runat="server" />
    <UserDefined:CustomFormView ID="frmRequestItem" runat="server" DataSourceID="dtsRequestItem" Style="width: 100%;">
        <%-- insert item template --%>
        <insertitemtemplate>
            <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
            <asp:HiddenField ID="txtSaveNew"     runat="server" />
            <asp:HiddenField ID="txtRequestSysNo"   runat="server"  />
            <asp:HiddenField ID="txtItemProvider"   runat="server" Value="ALL" />
            <div class="col-12" style="margin-bottom: 25px;">
                <div class="title2">
                    <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
                </div>
            </div>
            <%-- buttons --%>
            <asp:Panel runat="server"  ID="pnlButtons" class="buttons" style="margin-bottom: 7px;">
                <div class="btn-group-customize btn-group">
                    <asp:Button ID="btnShowLentItem"      runat="server"                      Text="Show Issued Item"      class="cssButtonSemilong"   Visible ="false"   />
                    <asp:Button ID="btnAddNewRequest"   runat="server"  Text="Add New Request"       class="cssButtonSemiLong"  onClick="btnAddNewRequest_Click"  />
                    <asp:Button ID="btnSaveAsDraft"   runat="server"  Text="Save as Draft"       class="cssButtonMid"  onClick="btnSaveAsDraft_Click" CommandArgument="Draft" />
                    <asp:Button ID="btnSaveRequestItem"   runat="server"  Text="Submit"       class="cssButton" OnClick="btnSaveRequestItem_Click" CommandArgument="Submit" />
                    <asp:Button ID="btnCloseRequestItem"  runat="server" CommandName="Cancel" Text="Close"      class="cssButton" CausesValidation="False" OnClick="btnCloseRequestItem_Click" />
                </div>
            </asp:Panel>
            <div class="row">
                <div class="col-12 col-md-4">
                    <asp:UpdatePanel ID="udpEmployeeSelect" runat="server" UpdateMode="Conditional" >
                        <ContentTemplate>
                            <asp:label ID="lblEmployeeName" runat="server" Text="Employee Name" CssClass="form-label" />
                            <asp:HiddenField ID="txtSelectedUserID" runat="server" OnValueChanged="txtSelectedUserID_OnValueChanged"/>
                            <asp:RequiredFieldValidator  Enabled="true" ID="rfvUserID" runat="server" ControlToValidate="txtEmployeeName" ErrorMessage="Please select employee" Display="None"/>
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceUserID1" runat="Server" TargetControlID="rfvUserID" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                            <div class="input-group" style="max-width:300px;">
                                <asp:TextBox ID="txtEmployeeName" runat="server" Text=""  MaxLength="100" class="form-control input cssTextBoxReadOnly" ReadOnly="true" Visible="false" />
                                <asp:DropDownList ID="lstEmployee" runat="server"  class="form-control input cssDropdownMandatory" OnTextChanged="lstEmployee_OnSelectedIndexChanged" AutoPostBack="true" OnDataBound="lstEmployee_DataBound" />
                                <div class="input-group-append">
                                    <UserDefined:GridPopup ID ="gppUser"
                                            Popup_URL = "popup_pages/EmployeeList.aspx"
                                            Popup_WindowName = "UserWindow"
                                            Popup_Width = "790px"
                                            Popup_Height = "485px"
                                            Popup_Left = "100px"
                                            Popup_Top = "100px"
                                            Parameter_Value1 = "Item"
                                            Button_CSS = "cssButtonPopUp"
                                            AutoPostBack = "True"    
                                            TargetControlID = "ctl00_cphBody_frmRequestItem_txtSelectedUserID"  
                                            runat = "server"/>
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                    <asp:UpdateProgress ID="UpdateProgress1" DynamicLayout="true" runat="server" AssociatedUpdatePanelID="udpEmployeeSelect">
                        <ProgressTemplate>
                            <div class="progress">
                                <div class="master-overlay" style="display:block;">
                                    <div class="overlay__inner">
                                        <div class="overlay__content">
                                            <span class="spinner"></span>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </ProgressTemplate>
                    </asp:UpdateProgress>
                </div>
                <div class="col-12 col-md-4">
                    <asp:label ID="lblRequestCategory" runat="server" Text="Item Type" CssClass="form-label"  />
                    <asp:DropDownList ID="lstSearchRequestCategory" runat="server" DataSourceID="dtsRequestTypeList" DataTextField="Description" DataValueField="Code"  class="form-control input cssDropdownMandatory"  OnDataBound="lstSearchRequestCategory_DataBound" OnSelectedIndexChanged="lstSearchRequestCategory_SelectedIndexChanged" AutoPostBack ="true" />
                    <asp:RequiredFieldValidator  Enabled="true" ID="rfvSearchRequestCategory" runat="server" ControlToValidate="lstSearchRequestCategory" ErrorMessage="Please select category" Display="None"/>
                    <ajaxToolkit:ValidatorCalloutExtender ID="vceSearchRequestCategory" runat="Server" TargetControlID="rfvSearchRequestCategory" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                </div>
            </div>
            <%--            <div class="col-12 col-md-6 form-inline">
                    <div class="form-group">
                        <label class="control-label" for="inputSuccess4">Input with success</label>
                        <input type="text" class="form-control" id="inputSuccess4" aria-describedby="inputSuccess4Status">
                    </div>


                </div>--%>
            <div class="cssBox">
                <div class="row">
                    <div class="col-12 col-md-4" >
                        <asp:label ID="lblEmployeeID" runat="server" Text="Employee ID"  cssclass="form-label" />
                        <asp:TextBox ID="txtEmployeeID" runat="server" Text='<%# Bind("Employee_ID") %>' class="form-control input cssTextBoxReadOnly"  ReadOnly="true" style="max-width:150px;"/>
                    </div>
                    <div class="col-12 col-md-4">
                        <asp:label ID="lblReportingTo" runat="server" Text="Employee ID"  cssclass="form-label" />
                        <asp:TextBox ID="txtReportingToName" runat="server" Text="" class="form-control input cssTextBoxReadOnly"  ReadOnly="true" style="max-width:300px;"/>
                    </div>
                    <div class="col-12 col-md-4" >
                        <asp:label ID="lblDepartment" runat="server" Text="Employee ID"  cssclass="form-label" />
                        <asp:TextBox ID="txtDepartmentName" runat="server" Text="" class="form-control input cssTextBoxReadOnly"  ReadOnly="true" style="max-width:300px;"/>
                    </div>
                </div>
                <div class="row">
                    <div class="col-12 col-md-4">
                        <asp:label ID="lblCompany" runat="server" Text="Employee ID"  cssclass="form-label" />
                        <asp:TextBox ID="txtCompanyName" runat="server" Text="" class="form-control input cssTextBoxReadOnly"  ReadOnly="true" style="max-width:300px;"/>
                    </div>
                    <div class="col-12 col-md-4">
                        <asp:label ID="lblHOD" runat="server" Text="Employee ID"  cssclass="form-label" />
                        <asp:TextBox ID="txtHODName" runat="server" Text="" class="form-control input cssTextBoxReadOnly"  ReadOnly="true" style="max-width:300px;"/>
                    </div>
                    <div class="col-12 col-md-4">
                        <asp:label ID="lblEmailAccount" runat="server" Text="Employee ID"  cssclass="form-label" />
                        <asp:TextBox ID="txtEmailAccount" runat="server" Text="" class="form-control input cssTextBoxReadOnly"  ReadOnly="true" style="max-width:250px;"/>
                    </div>
                </div>
            </div>
            <br />
            <asp:MultiView runat="server" ID="mvNewRequest" ActiveViewIndex="1" OnActiveViewChanged="mvNewRequest_ActiveViewChanged">
                <asp:View runat="server" ID="vwDraftList">
                    <asp:Label runat="server" ID="lblDraftRejectedRequest" CssClass="cssLabel form-label" Text="Draft/Rejected Request"></asp:Label>
                    <br />
                    <asp:UpdatePanel ID="udpApproval" runat="server" UpdateMode="Conditional" >
                        <ContentTemplate>
                            <UserDefined:CustomGridview id="gvwApproval" runat="server" 
                               
                                CellPadding="4"  
                                PagerSettings-Position="Top"                   
                                GridLines="Both" 
                                AllowPaging="False" 
                                PageSize="10"
                                DataKeyNames="Request_Sys_No" 
                                AllowSorting="true"
                                EmptyDataText='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.GridNoRecord, "There is no record found")%>'
                                AutoGenerateColumns="false"                                                                                 
                                     CssClass="table table-bordered table-condensed table-hover"
                    HeaderStyle-CssClass="cssGridViewHeader"
                    RowStyle-CssClass="cssGridViewRow"
                    AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                    PagerStyle-CssClass="cssGridPager"
                    EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">         
                    <Columns>
                     
                      <asp:TemplateField HeaderText="Request Ref No" SortExpression="Request_Ref_No" ItemStyle-Width ="120px">
                        <ItemTemplate >
                            <asp:Label       ID="lblRequestRefNo"     runat="server"  Text='<%# Eval("Request_ID")%>'      Width="120px"  ToolTip="" />
                            <asp:HiddenField ID="txtRequestSysNo"     runat="server"  Value='<%# Eval("Request_Sys_No")%>'/>
                            <asp:HiddenField ID="txtNavigateURL"     runat="server"  Value='<%# Eval("Navigate_URL")%>'/>
                            <asp:HiddenField ID="txtUserID"     runat="server"  Value='<%# Eval("User_ID")%>'/>
                           <asp:HiddenField ID="txtSystemCode"     runat="server"  Value='<%# Eval("System_Code")%>'/>
                        </ItemTemplate>
                      </asp:TemplateField> 
                      <asp:TemplateField HeaderText="Request Date" SortExpression="Request_Date" ItemStyle-Width ="80px" >
                        <ItemTemplate >
                            <asp:Label       ID="lblRequestDate"  runat="server" Text='<%# Eval("Creation_Date") %>'   Width="80px"   />
                        </ItemTemplate>
                      </asp:TemplateField> 
                     
                      <asp:TemplateField HeaderText="Item Type"  SortExpression="System_Description" ItemStyle-Width ="150px">
                        <ItemTemplate >
                            <asp:Label       ID="lblSystemDesc"     runat="server" Text='<%# Eval("System_Description")%>'      Width="150px"   />
              
                        </ItemTemplate>
                      </asp:TemplateField> 
                      <asp:TemplateField HeaderText="Status"  SortExpression="Status_Desc" ItemStyle-Width ="100px">
                        <ItemTemplate >
                            <asp:Label       ID="lblStatusDesc"     runat="server" Text='<%# Eval("Status_Desc")%>'      Width="100px"   />
              
                        </ItemTemplate>
                      </asp:TemplateField> 
                      
                      <asp:TemplateField HeaderText="Modify" ItemStyle-Width ="60px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" >
                        <ItemTemplate >
                          
                         <asp:HyperLink ID="btnView" Text="Modify" runat="server" Font-Underline="true" NavigateUrl='<%# "~/RequestItemEntry.aspx?t=ITEM&id=" + Eval("Request_Sys_No") + "&type=O&eid=" + Eval("Emp_ID") %>'></asp:HyperLink>
        
                        </ItemTemplate>
                      </asp:TemplateField> 
          
                    </Columns>  
                  </UserDefined:CustomGridview>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </asp:View>
                <asp:View runat="server" ID="vwNewEntryScreen">
                    <asp:Label       ID="lblRequestitemRemark"     runat="server" Text='<%# GeneralManager.GetRequestItemRemark%>'    />
                    <ajaxToolkit:TabContainer ID="tcRequestItem" runat="server" CssClass="tab-custom" Width="100%">
        <ajaxToolkit:TabPanel ID="tpIT" runat="server" HeaderText="IT Item Request" Enabled="true" Width="100%">
          <ContentTemplate>
         
      
     
             <div class="row">
              <div class="col-12 col-lg-6">

                <UserDefined:CustomGridview id="gvwITLeft" runat="server" 
                  BorderStyle="None"
                  CellPadding="0"  
                  PagerSettings-Position="Top"                   
                  GridLines="None"  
                  AllowPaging="False" 
                  PageSize="10"
                  DataKeyNames="Category_Code" 
                  AllowSorting="true"
                  EmptyDataText=""  
                  ShowHeader="false"                                         
                  AutoGenerateColumns="false"       
                  OnRowDataBound="Item_RowDataBound"
                  
                  >            
                  <Columns>
                    <asp:TemplateField  >

                      <ItemTemplate >
                          <asp:HiddenField ID="txtItemCategoryCode"  runat="server" Value='<%# Bind("Category_Code") %>' />
                          <asp:HiddenField ID="txtItemFormCode"  runat="server" Value='<%# Bind("ItemForm_Code") %>' />
                          <asp:HiddenField ID="txtItemColumnCode"  runat="server" Value='<%# Bind("ItemColumn_Code") %>' />
                          <asp:HiddenField ID="txtControlTypeCode"  runat="server" Value='<%# Bind("ControlType_Code") %>' />
                          <asp:HiddenField ID="txtItemProviderCode"  runat="server" Value='<%# Bind("ItemProvider_Code") %>' />
                          <asp:Label       ID="lblCategoryDesc"     runat="server" Text='<%# Bind("Category_Desc") %>'  CssClass="cssScreenTitle" />
                          <asp:button ID="btnAddRow" runat="server"  visible="false" Text="Add New" CssClass="cssButton"  CausesValidation="false"/>
                          <br />
                          <asp:Label       ID="lblExternalRemarks"     runat="server" Text='<%# Bind("Category_Remark_External") %>'  />
                          <br />
                          <UserDefined:CustomGridview id="gvwItemDetails" runat="server" 
                              BorderStyle="None"
                              CellPadding="0"  
                              PagerSettings-Position="Top"                   
                              GridLines="None"  
                              AllowPaging="False" 
                              PageSize="10"
                              DataKeyNames="Item_Code" 
                              AllowSorting="true"
                              EmptyDataText=""  
                              ShowHeader="true"                                         
                              AutoGenerateColumns="false"                                                                                 
                              width="100%"
                              OnRowDataBound="ItemDetails_RowDataBound"
                              CssClass="table table-bordered table-condensed table-hover"
                              >            
                              <Columns>
                                <asp:TemplateField HeaderText="" visible="false" ItemStyle-Width="40px">
                                  <ItemTemplate >
                                    <asp:HiddenField ID="txtRequestItemAction"  runat="server" Value='<%# Bind("RequestItemAction_Code") %>' />
                                    <asp:CheckBox ID="chkRequest"  runat="server" OnCheckedChanged="chkRequest_CheckedChanged" AutoPostBack="true"  />
                                    <asp:CheckBox ID="chkRevoke"  runat="server" visible="false" />
                                  </ItemTemplate>
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText=""  visible="false" >
                                  <ItemTemplate >
                                      <asp:DropDownList ID="lstRequestCompany"  runat="server" class="cssDropdown" Width="150px" AutoPostBack="True" OnDataBound="lstRequestCompany_DataBound"   />
                                      <asp:DropDownList ID="lstRequestBank"  runat="server"  class="cssDropdown" Width="150px" AutoPostBack="True" OnDataBound="lstRequestBank_DataBound"   />
                                  </ItemTemplate>
                                </asp:TemplateField>                                 
                                <asp:TemplateField HeaderText=""  visible="false" ItemStyle-Width="60px">
                                  <ItemTemplate >
                                      <asp:Label ID="lblRequestAction" runat="server"></asp:Label>
                                  </ItemTemplate>
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="Item"  visible="false" ItemStyle-Width="300px"  HeaderStyle-HorizontalAlign ="Left" >

                                  <ItemTemplate >
                                      <asp:ImageButton ID="btnAttachmentView" runat="server" ImageUrl="~/images/icons/iconAttach.png" />
                                      <asp:HiddenField ID="txtItemCode"  runat="server" Value='<%# Bind("Item_Code") %>' />
                                        <asp:HiddenField ID="hdAttachement"  runat="server" Value='<%# Bind("HasItemAttachment") %>' />
                                        <asp:HiddenField ID="hdRemark_External"  runat="server" Value='<%# Bind("Remark_External") %>' />
                                      <asp:Label       ID="lblItemDesc"  runat="server" Text='<%# Bind("Item_Desc") %>' CssClass="cssLabel"   />
                           
                                      
                                  </ItemTemplate>
                                </asp:TemplateField> 

                                <asp:TemplateField HeaderText="Quantity"  visible="false"  HeaderStyle-HorizontalAlign ="Left" >
                                  <ItemTemplate >
                                       <asp:TextBox      ID="txtQuantity"  runat="server" Width="60px" CssClass="cssTextBox" Text='<%# Bind("Quantity") %>'/>
                                       <asp:RangeValidator ID="rvdQuantity" runat="server" ControlToValidate="txtQuantity" ErrorMessage="Please enter Quantity between 1 and 999" MaximumValue="999" MinimumValue="0.001" Type="Double" Display="none" Enabled="false"/>
                                       <ajaxToolkit:ValidatorCalloutExtender ID="vceQuantity" runat="Server" TargetControlID="rvdQuantity" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
                                  </ItemTemplate>                                  
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="Remarks" HeaderStyle-HorizontalAlign ="Left"   visible="false">
                                  <ItemTemplate >
                                      <asp:TextBox      ID="txtRemarks"  runat="server" Width="180px" CssClass="cssTextBox" Text='<%# Bind("Remark") %>' MaxLength="8000" ToolTip='<%# Bind("Remark") %>'/>
                                  </ItemTemplate>                                
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText=""  visible="false">
                                  <ItemTemplate >
                                  
                                      <asp:DropDownList ID="lstRemarks"  runat="server" Width="180px" OnDataBound="lstRemarks_DataBound" />
                                  </ItemTemplate>                                
                                </asp:TemplateField>                                
                              </Columns>  
                            </UserDefined:CustomGridview>
                           <br />
                      </ItemTemplate>
                    </asp:TemplateField> 
                   
                  </Columns>  
                </UserDefined:CustomGridview>
               
              </div>
               <div class="col-12 col-lg-6">
                <UserDefined:CustomGridview id="gvwITRight" runat="server" 
                  BorderStyle="None"
                  CellPadding="0"  
                  PagerSettings-Position="Top"                   
                  GridLines="None"  
                  AllowPaging="False" 
                  PageSize="10"
                  DataKeyNames="Category_Code" 
                  AllowSorting="true"
                  EmptyDataText=""  
                  ShowHeader="false"                                         
                  AutoGenerateColumns="false" 
                  OnRowDataBound="Item_RowDataBound"
                  
                  >            
                  <Columns>
                    <asp:TemplateField  >

                      <ItemTemplate >
                          <asp:HiddenField ID="txtItemCategoryCode"  runat="server" Value='<%# Bind("Category_Code") %>' />
                          <asp:HiddenField ID="txtItemFormCode"  runat="server" Value='<%# Bind("ItemForm_Code") %>' />
                          <asp:HiddenField ID="txtItemColumnCode"  runat="server" Value='<%# Bind("ItemColumn_Code") %>' />
                          <asp:HiddenField ID="txtControlTypeCode"  runat="server" Value='<%# Bind("ControlType_Code") %>' />
                          <asp:HiddenField ID="txtItemProviderCode"  runat="server" Value='<%# Bind("ItemProvider_Code") %>' />
                          <asp:Label       ID="lblCategoryDesc"     runat="server" Text='<%# Bind("Category_Desc") %>'  CssClass="cssScreenTitle" />
                          <asp:button ID="btnAddRow" runat="server"  visible="false" Text="Add New" CssClass="cssButton"  CausesValidation="false"/>
                          <br />
                          <asp:Label       ID="lblExternalRemarks"     runat="server" Text='<%# Bind("Category_Remark_External") %>'  />
                          <br />
                          <UserDefined:CustomGridview id="gvwItemDetails" runat="server" 
                              BorderStyle="None"
                              CellPadding="0"  
                              PagerSettings-Position="Top"                   
                              GridLines="None"  
                              AllowPaging="False" 
                              PageSize="10"
                              DataKeyNames="Item_Code" 
                              AllowSorting="true"
                              EmptyDataText=""  
                              ShowHeader="true"                                         
                              AutoGenerateColumns="false"                                                                                 
                              width="100%"
                              OnRowDataBound="ItemDetails_RowDataBound"
                              CssClass="table table-bordered table-condensed table-hover">            
                              <Columns>
                                <asp:TemplateField HeaderText="" visible="false" ItemStyle-Width="40px">
                                  <ItemTemplate >
                                    <asp:HiddenField ID="txtRequestItemAction"  runat="server" Value='<%# Bind("RequestItemAction_Code") %>' />
                                    <asp:CheckBox ID="chkRequest"  runat="server" OnCheckedChanged="chkRequest_CheckedChanged" AutoPostBack="true"  />
                                    <asp:CheckBox ID="chkRevoke"  runat="server"  visible="false"/>
                                  </ItemTemplate>
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText=""  visible="false" >
                                  <ItemTemplate >
                                      <asp:DropDownList ID="lstRequestCompany"  runat="server" class="cssDropdown" Width="150px" AutoPostBack="True" OnDataBound="lstRequestCompany_DataBound"   />
                                      <asp:DropDownList ID="lstRequestBank"  runat="server"  class="cssDropdown" Width="150px" AutoPostBack="True" OnDataBound="lstRequestBank_DataBound"   />
                                  </ItemTemplate>
                                </asp:TemplateField>                                 
                                <asp:TemplateField HeaderText=""  visible="false" ItemStyle-Width="60px">
                                  <ItemTemplate >
                                      
                                      <asp:Label ID="lblRequestAction" runat="server"></asp:Label>
                                  </ItemTemplate>
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="Item"  visible="false" ItemStyle-Width="300px"  HeaderStyle-HorizontalAlign ="Left" >

                                  <ItemTemplate >
                                      <asp:ImageButton ID="btnAttachmentView" runat="server" ImageUrl="~/images/icons/iconAttach.png" />
                                             <asp:HiddenField ID="hdAttachement"  runat="server" Value='<%# Bind("HasItemAttachment") %>' />
                                        <asp:HiddenField ID="hdRemark_External"  runat="server" Value='<%# Bind("Remark_External") %>' />
                                      <asp:HiddenField ID="txtItemCode"  runat="server" Value='<%# Bind("Item_Code") %>' />
                                      <asp:Label       ID="lblItemDesc"  runat="server" Text='<%# Bind("Item_Desc") %>' CssClass="cssLabel"   />
                                  </ItemTemplate>
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="Quantity"  visible="false"  HeaderStyle-HorizontalAlign ="Left" >
                                  <ItemTemplate >
                                       <asp:TextBox      ID="txtQuantity"  runat="server" Width="60px" CssClass="cssTextBox" Text='<%# Bind("Quantity") %>'/>
                                       <asp:RangeValidator ID="rvdQuantity" runat="server" ControlToValidate="txtQuantity" ErrorMessage="Please enter Quantity between 1 and 999" MaximumValue="999" MinimumValue="0.001" Type="Double" Display="none" Enabled="false"/>
                                       <ajaxToolkit:ValidatorCalloutExtender ID="vceQuantity" runat="Server" TargetControlID="rvdQuantity" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
                                  </ItemTemplate>                                  
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="Remarks" HeaderStyle-HorizontalAlign ="Left"   visible="false">
                                  <ItemTemplate >
                                      <asp:TextBox      ID="txtRemarks"  runat="server" Width="180px" CssClass="cssTextBox" Text='<%# Bind("Remark") %>' MaxLength="8000" ToolTip='<%# Bind("Remark") %>' />
                                  </ItemTemplate>                                
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText=""  visible="false">
                                  <ItemTemplate >
                                  
                                      <asp:DropDownList ID="lstRemarks"  runat="server" Width="180px" OnDataBound="lstRemarks_DataBound" />
                                  </ItemTemplate>                                
                                </asp:TemplateField>                                
                              </Columns>  
                            </UserDefined:CustomGridview>
                           <br />
                      </ItemTemplate>
                    </asp:TemplateField> 
                   
                  </Columns>  
                </UserDefined:CustomGridview>

              </div>             
            </div>
            <div class="row">
              <div class="col-12">
                <asp:Label       ID="lblITRemarks"     runat="server" Text="Remarks"  CssClass="cssScreenTitle form-label" />
                <asp:TextBox      ID="txtITRemarks"  runat="server"  Height="40px" MaxLength="8000"   TextMode="MultiLine" CssClass="form-control input" />
              </div>
            </div>

         
       
          
        </ContentTemplate>
        </ajaxToolkit:TabPanel>
        <ajaxToolkit:TabPanel ID="tpHR" runat="server" HeaderText="Admin Item Request" Width="100%">
          <ContentTemplate>
      
      
            <div class="row">
               <div class="col-12 col-lg-6">
                <UserDefined:CustomGridview id="gvwHRLeft" runat="server" 
                  BorderStyle="None"
                  CellPadding="0"  
                  PagerSettings-Position="Top"                   
                  GridLines="None"  
                  AllowPaging="False" 
                  PageSize="10"
                  DataKeyNames="Category_Code" 
                  AllowSorting="true"
                  EmptyDataText=""  
                  ShowHeader="false"                                         
                  AutoGenerateColumns="false"                                                                                 
                  width="95%"
                  OnRowDataBound="Item_RowDataBound"
                  
                  >            
                  <Columns>
                    <asp:TemplateField  >

                      <ItemTemplate >
                          <asp:HiddenField ID="txtItemCategoryCode"  runat="server" Value='<%# Bind("Category_Code") %>' />
                          <asp:HiddenField ID="txtItemFormCode"  runat="server" Value='<%# Bind("ItemForm_Code") %>' />
                          <asp:HiddenField ID="txtItemColumnCode"  runat="server" Value='<%# Bind("ItemColumn_Code") %>' />
                          <asp:HiddenField ID="txtControlTypeCode"  runat="server" Value='<%# Bind("ControlType_Code") %>' />
                          <asp:HiddenField ID="txtItemProviderCode"  runat="server" Value='<%# Bind("ItemProvider_Code") %>' />
                          <asp:Label       ID="lblCategoryDesc"     runat="server" Text='<%# Bind("Category_Desc") %>'  CssClass="cssScreenTitle" />
                          <asp:button ID="btnAddRow" runat="server" OnClick="btnHRAddRow_Click" visible="false" Text="Add New" CssClass="cssButton"  CausesValidation="false"/>
                          <br />
                          <asp:Label       ID="lblExternalRemarks"     runat="server" Text='<%# Bind("Category_Remark_External") %>'  />
                          <br />
                          <UserDefined:CustomGridview id="gvwItemDetails" runat="server" 
                              BorderStyle="None"
                              CellPadding="0"  
                              PagerSettings-Position="Top"                   
                              GridLines="None"  
                              AllowPaging="False" 
                              PageSize="10"
                              DataKeyNames="Item_Code" 
                              AllowSorting="true"
                              EmptyDataText=""  
                              ShowHeader="true"                                         
                              AutoGenerateColumns="false"                                                                                 
                              width="100%"
                              OnRowDataBound="ItemDetails_RowDataBound"
                              CssClass="table table-bordered table-condensed table-hover"
                              >            
                              <Columns>
                                <asp:TemplateField HeaderText="" visible="false" ItemStyle-Width="40px">
                                  <ItemTemplate >
                                    <asp:HiddenField ID="txtRequestItemAction"  runat="server" Value='<%# Bind("RequestItemAction_Code") %>' />
                                    <asp:CheckBox ID="chkRequest"  runat="server" OnCheckedChanged="chkRequest_CheckedChanged" AutoPostBack="true"  />
                                    <asp:CheckBox ID="chkRevoke"  runat="server"  visible="false"/>
                                  </ItemTemplate>
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText=""  visible="false" >
                                  <ItemTemplate >
                                      <asp:DropDownList ID="lstRequestCompany"  runat="server" class="cssDropdown" Width="150px" AutoPostBack="True" OnDataBound="lstRequestCompany_DataBound"   />
                                      <asp:DropDownList ID="lstRequestBank"  runat="server"  class="cssDropdown" Width="150px" AutoPostBack="True" OnDataBound="lstRequestBank_DataBound"   />
                                  </ItemTemplate>
                                </asp:TemplateField>                                 
                                <asp:TemplateField HeaderText=""  visible="false" ItemStyle-Width="60px">
                                  <ItemTemplate >
                                      
                                      <asp:Label ID="lblRequestAction" runat="server"></asp:Label>
                                  </ItemTemplate>
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="Item"  visible="false" ItemStyle-Width="300px"  HeaderStyle-HorizontalAlign ="Left" >

                                  <ItemTemplate >
                                        <asp:ImageButton ID="btnAttachmentView" runat="server" ImageUrl="~/images/icons/iconAttach.png" />
                                             <asp:HiddenField ID="hdAttachement"  runat="server" Value='<%# Bind("HasItemAttachment") %>' />
                                        <asp:HiddenField ID="hdRemark_External"  runat="server" Value='<%# Bind("Remark_External") %>' />
                                      <asp:HiddenField ID="txtItemCode"  runat="server" Value='<%# Bind("Item_Code") %>' />
                                      <asp:Label       ID="lblItemDesc"  runat="server" Text='<%# Bind("Item_Desc") %>' CssClass="cssLabel"   />
                                  </ItemTemplate>
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="Quantity"  visible="false"  HeaderStyle-HorizontalAlign ="Left" >
                                  <ItemTemplate >
                                       <asp:TextBox      ID="txtQuantity"  runat="server" Width="60px" CssClass="cssTextBox" Text='<%# Bind("Quantity") %>'/>
                                       <asp:RangeValidator ID="rvdQuantity" runat="server" ControlToValidate="txtQuantity" ErrorMessage="Please enter Quantity between 1 and 999" MaximumValue="999" MinimumValue="0.001" Type="Double" Display="none" Enabled="false"/>
                                       <ajaxToolkit:ValidatorCalloutExtender ID="vceQuantity" runat="Server" TargetControlID="rvdQuantity" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
                                  </ItemTemplate>                                  
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="Remarks" HeaderStyle-HorizontalAlign ="Left"   visible="false">
                                  <ItemTemplate >
                                      <asp:TextBox      ID="txtRemarks"  runat="server" Width="180px" CssClass="cssTextBox" Text='<%# Bind("Remark") %>' MaxLength="8000" ToolTip='<%# Bind("Remark") %>' />
                                  </ItemTemplate>                                
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText=""  visible="false">
                                  <ItemTemplate >
                                  
                                      <asp:DropDownList ID="lstRemarks"  runat="server" Width="180px" OnDataBound="lstRemarks_DataBound" />
                                  </ItemTemplate>                                
                                </asp:TemplateField>                                
                              </Columns>  
                            </UserDefined:CustomGridview>

                          <UserDefined:CustomGridview 
                               id="gvwCustom" 
                               runat="server"
                                        Width="97%"
                                        CellPadding="4"  
                                        PagerSettings-Position="Top"                   
                                        GridLines="Both" 
                                        AllowPaging="False" 
                                        PageSize="10"
                                        AllowSorting="true"
                                        AutoGenerateColumns="false"                                                                                 
                                             CssClass="table table-bordered table-condensed table-hover">         
                              <Columns>
                                <asp:TemplateField HeaderText="Selected">
                                  <ItemTemplate >
                                      <asp:HiddenField ID="txtCustomCode" runat="server" Value='<%# Bind("Item_Code") %>'></asp:HiddenField>
                                      <asp:Label ID="lblCustomDesc" runat="server" Text='<%# Bind("Item_Desc") %>'></asp:Label>
                                  </ItemTemplate>
                                </asp:TemplateField>        
                                <asp:TemplateField HeaderText="" ItemStyle-Width="40px"  >
                                  <ItemTemplate>
                                      <asp:ImageButton ID = "btnDeleteRow"   runat="server"  ImageUrl="~/images/gridview/delete.png"  OnClick="btnDeleteRow_Click" CausesValidation="false" />
                                  </ItemTemplate>
                                </asp:TemplateField>                         
                              </Columns>  
                            </UserDefined:CustomGridview>

<%--                            <UserDefined:CustomGridview id="gvwCustom" runat="server" 
                              BorderStyle="None"
                              CellPadding="0"  
                              PagerSettings-Position="Top"                   
                              GridLines="None"  
                              AllowPaging="False" 
                              PageSize="10"
                              DataKeyNames="Item_Code" 
                              AllowSorting="true"
                              EmptyDataText=""  
                              ShowHeader="true"                                         
                              AutoGenerateColumns="false"                                                                                 
                              width="100%"
                              >            
                              <Columns>
                                <asp:TemplateField HeaderText=""   >
                                  <ItemTemplate >
                                      <asp:HiddenField ID="txtCustomCode" runat="server" Value='<%# Bind("Item_Code") %>'></asp:HiddenField>
                                      <asp:Label ID="lblCustomDesc" runat="server" Text='<%# Bind("Item_Desc") %>'></asp:Label>
                                  </ItemTemplate>
                                </asp:TemplateField>        
                                <asp:TemplateField HeaderText=""   >
                                  <ItemTemplate>
                                      <asp:ImageButton ID = "btnDeleteRow"   runat="server"  ImageUrl="~/images/gridview/delete.png"  OnClick="btnDeleteRow_Click" CausesValidation="false" />
                                  </ItemTemplate>
                                </asp:TemplateField>                         
                              </Columns>  
                            </UserDefined:CustomGridview>--%>
                            
                             <asp:Panel ID="pnlCabKeyRow" runat="server" Visible="false">
                                 
                             <table class="table table-bordered table-condensed table-hover" cellspacing="0" cellpadding="4" rules="all" border="1"  style="width:97%;border-collapse:collapse;">
                                <tbody><tr class="cssGridViewRow">
                                 
                                  
                                  <td>
                                    <asp:DropDownList ID="lstRequestSelectName"  runat="server" class="cssDropdown" style="width:100%;" AutoPostBack="True" OnDataBound="lstRequestSelectName_DataBound" OnSelectedIndexChanged="lstRequestSelectName_SelectedIndexChanged" />
                                    <asp:RequiredFieldValidator ID="rfvRequestSelectName" runat="server" ControlToValidate="lstRequestSelectName" ErrorMessage="Please Select Name" Display="none" ValidationGroup="CabinetKeyValidation" />
                                    <ajaxToolkit:ValidatorCalloutExtender ID="vceRequestSelectName" runat="Server" TargetControlID="rfvRequestSelectName" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
                                 </td>

                                    <td>
                                    <asp:DropDownList ID="lstRequestSelectType"  runat="server"  class="cssDropdown" style="width:100%;" AutoPostBack="True" OnDataBound="lstRequestSelectType_DataBound" OnSelectedIndexChanged="lstRequestSelectType_SelectedIndexChanged"  />
                                    <asp:RequiredFieldValidator ID="rfvRequestSelectType" runat="server" ControlToValidate="lstRequestSelectType" ErrorMessage="Please Select Type" Display="none" ValidationGroup="CabinetKeyValidation" />
                                    <ajaxToolkit:ValidatorCalloutExtender ID="vceRequestSelectType" runat="Server" TargetControlID="rfvRequestSelectType" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
                                 </td>

                                  <td>
                                    <asp:DropDownList ID="lstRequestSelectLocation"  runat="server" class="cssDropdown" style="width:100%;"  OnDataBound="lstRequestSelectLocation_DataBound"    />
                                    <asp:RequiredFieldValidator ID="rfvRequestSelectLocation" runat="server" ControlToValidate="lstRequestSelectLocation" ErrorMessage="Please Select Location" Display="none" ValidationGroup="CabinetKeyValidation" />
                                    <ajaxToolkit:ValidatorCalloutExtender ID="vceRequestSelectLocation" runat="Server" TargetControlID="rfvRequestSelectLocation" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
                                </td>
                                  <td style="width:60px;">
                                    <asp:ImageButton ID = "btnAddNewRow"   runat="server"  ImageUrl="~/images/gridview/add.png"  OnClick="btnHRAddNewRow_Click" CausesValidation="true" ValidationGroup="CabinetKeyValidation" />
                                    <asp:ImageButton ID = "btnCancelNewRow"   runat="server"  ImageUrl="~/images/gridview/cancel.png"  OnClick="btnHRCancelNewRow_Click" CausesValidation="false" />
                                  </td>
                                  
                                </tr></tbody>
                             </table>
                             </asp:Panel>
                           <br />
                      </ItemTemplate>
                    </asp:TemplateField> 
                   
                  </Columns>  
                </UserDefined:CustomGridview>
               
              </div>
               <div class="col-12 col-lg-6">
                <UserDefined:CustomGridview id="gvwHRRight" runat="server" 
                  BorderStyle="None"
                  CellPadding="0"  
                  PagerSettings-Position="Top"                   
                  GridLines="None"  
                  AllowPaging="False" 
                  PageSize="10"
                  DataKeyNames="Category_Code" 
                  AllowSorting="true"
                  EmptyDataText=""  
                  ShowHeader="false"                                         
                  AutoGenerateColumns="false"                                                                                 
                  width="95%"
                  OnRowDataBound="Item_RowDataBound"
                  
                  >            
                  <Columns>
                    <asp:TemplateField  >

                      <ItemTemplate >
                          <asp:HiddenField ID="txtItemCategoryCode"  runat="server" Value='<%# Bind("Category_Code") %>' />
                          <asp:HiddenField ID="txtItemFormCode"  runat="server" Value='<%# Bind("ItemForm_Code") %>' />
                          <asp:HiddenField ID="txtItemColumnCode"  runat="server" Value='<%# Bind("ItemColumn_Code") %>' />
                          <asp:HiddenField ID="txtControlTypeCode"  runat="server" Value='<%# Bind("ControlType_Code") %>' />
                          <asp:HiddenField ID="txtItemProviderCode"  runat="server" Value='<%# Bind("ItemProvider_Code") %>' />
                          <asp:Label       ID="lblCategoryDesc"     runat="server" Text='<%# Bind("Category_Desc") %>'  CssClass="cssScreenTitle" />
                          <asp:button ID="btnAddRow" runat="server" OnClick="btnHRAddRow_Click" visible="false" Text="Add New" style="float:right;"  CssClass="cssButton"  CausesValidation="false"/>
                          <br />
                          <asp:Label       ID="lblExternalRemarks"     runat="server" Text='<%# Bind("Category_Remark_External") %>'  />
                          <br />
                          <UserDefined:CustomGridview id="gvwItemDetails" runat="server" 
                              BorderStyle="None"
                              CellPadding="0"  
                              PagerSettings-Position="Top"                   
                              GridLines="None"  
                              AllowPaging="False" 
                              PageSize="10"
                              DataKeyNames="Item_Code" 
                              AllowSorting="true"
                              EmptyDataText=""  
                              ShowHeader="true"                                         
                              AutoGenerateColumns="false"                                                                                 
                              width="100%"
                              OnRowDataBound="ItemDetails_RowDataBound"
                              CssClass="table table-bordered table-condensed table-hover"
                              >            
                              <Columns>
                                <asp:TemplateField HeaderText="" visible="false" ItemStyle-Width="40px">
                                  <ItemTemplate >
                                    <asp:HiddenField ID="txtRequestItemAction"  runat="server" Value='<%# Bind("RequestItemAction_Code") %>' />
                                    <asp:CheckBox ID="chkRequest"  runat="server" OnCheckedChanged="chkRequest_CheckedChanged" AutoPostBack="true"  />
                                    <asp:CheckBox ID="chkRevoke"  runat="server"  visible="false"/>
                                  </ItemTemplate>
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText=""  visible="false" >
                                  <ItemTemplate >
                                      <asp:DropDownList ID="lstRequestCompany"  runat="server" class="cssDropdown" Width="150px" AutoPostBack="True" OnDataBound="lstRequestCompany_DataBound"   />
                                      <asp:DropDownList ID="lstRequestBank"  runat="server"  class="cssDropdown" Width="150px" AutoPostBack="True" OnDataBound="lstRequestBank_DataBound"   />
                                  </ItemTemplate>
                                </asp:TemplateField>                                 
                                <asp:TemplateField HeaderText=""  visible="false" ItemStyle-Width="60px">
                                  <ItemTemplate >
                                      
                                    <asp:Label ID="lblRequestAction" runat="server"></asp:Label>
                                  </ItemTemplate>
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="Item"  visible="false" ItemStyle-Width="300px"  HeaderStyle-HorizontalAlign ="Left" >

                                  <ItemTemplate >
                                      <asp:ImageButton ID="btnAttachmentView" runat="server" ImageUrl="~/images/icons/iconAttach.png" />
                                             <asp:HiddenField ID="hdAttachement"  runat="server" Value='<%# Bind("HasItemAttachment") %>' />
                                        <asp:HiddenField ID="hdRemark_External"  runat="server" Value='<%# Bind("Remark_External") %>' />
                                      <asp:HiddenField ID="txtItemCode"  runat="server" Value='<%# Bind("Item_Code") %>' />
                                      <asp:Label       ID="lblItemDesc"  runat="server" Text='<%# Bind("Item_Desc") %>' CssClass="cssLabel"   />
                                  </ItemTemplate>
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="Quantity"  visible="false"  HeaderStyle-HorizontalAlign ="Left" >
                                  <ItemTemplate >
                                       <asp:TextBox      ID="txtQuantity"  runat="server" Width="60px" CssClass="cssTextBox" Text='<%# Bind("Quantity") %>'/>
                                       <asp:RangeValidator ID="rvdQuantity" runat="server" ControlToValidate="txtQuantity" ErrorMessage="Please enter Quantity between 1 and 999" MaximumValue="999" MinimumValue="0.001" Type="Double" Display="none" Enabled="false"/>
                                       <ajaxToolkit:ValidatorCalloutExtender ID="vceQuantity" runat="Server" TargetControlID="rvdQuantity" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
                                  </ItemTemplate>                                  
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="Remarks" HeaderStyle-HorizontalAlign ="Left"   visible="false">
                                  <ItemTemplate >
                                      <asp:TextBox      ID="txtRemarks"  runat="server" Width="180px" CssClass="cssTextBox" Text='<%# Bind("Remark") %>' MaxLength="8000" ToolTip='<%# Bind("Remark") %>' />
                                  </ItemTemplate>                                
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText=""  visible="false">
                                  <ItemTemplate >
                                  
                                      <asp:DropDownList ID="lstRemarks"  runat="server" Width="180px" OnDataBound="lstRemarks_DataBound" />
                                  </ItemTemplate>                                
                                </asp:TemplateField>                                
                              </Columns>  
                            </UserDefined:CustomGridview>
                           
                           
                          
                           <UserDefined:CustomGridview 
                               id="gvwCustom" 
                               runat="server"
                                        Width="97%"
                                        CellPadding="4"  
                                        PagerSettings-Position="Top"                   
                                        GridLines="Both" 
                                        AllowPaging="False" 
                                        PageSize="10"
                                        AllowSorting="true"
                                        AutoGenerateColumns="false"                                                                                 
                                             CssClass="table table-bordered table-condensed table-hover">         
                              <Columns>
                                <asp:TemplateField HeaderText="Selected">
                                  <ItemTemplate >
                                      <asp:HiddenField ID="txtCustomCode" runat="server" Value='<%# Bind("Item_Code") %>'></asp:HiddenField>
                                      <asp:Label ID="lblCustomDesc" runat="server" Text='<%# Bind("Item_Desc") %>'></asp:Label>
                                  </ItemTemplate>
                                </asp:TemplateField>        
                                <asp:TemplateField HeaderText="" ItemStyle-Width="40px"  >
                                  <ItemTemplate>
                                      <asp:ImageButton ID = "btnDeleteRow"   runat="server"  ImageUrl="~/images/gridview/delete.png"  OnClick="btnDeleteRow_Click" CausesValidation="false" />
                                  </ItemTemplate>
                                </asp:TemplateField>                         
                              </Columns>  
                            </UserDefined:CustomGridview>



                            
                             <asp:Panel ID="pnlCabKeyRow" runat="server" Visible="false">

                                 

                            <table class="table table-bordered table-condensed table-hover" cellspacing="0" cellpadding="4" rules="all" border="1"  style="width:97%;border-collapse:collapse;">
                                <tbody><tr class="cssGridViewRow">
                                  <td>
                                    <asp:DropDownList ID="lstRequestSelectName"  runat="server" class="cssDropdown" style="width:100%;" AutoPostBack="True" OnDataBound="lstRequestSelectName_DataBound"  OnSelectedIndexChanged="lstRequestSelectName_SelectedIndexChanged" />
                                    <asp:RequiredFieldValidator ID="rfvRequestSelectName" runat="server" ControlToValidate="lstRequestSelectName" ErrorMessage="Please Select Name" Display="none" ValidationGroup="CabinetKeyValidation" />
                                    <ajaxToolkit:ValidatorCalloutExtender ID="vceRequestSelectName" runat="Server" TargetControlID="rfvRequestSelectName" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
                                 </td>
                                  <td>
                                    <asp:DropDownList ID="lstRequestSelectType"  runat="server"  class="cssDropdown" style="width:100%;" AutoPostBack="True" OnDataBound="lstRequestSelectType_DataBound" OnSelectedIndexChanged="lstRequestSelectType_SelectedIndexChanged"  />
                                    <asp:RequiredFieldValidator ID="rfvRequestSelectType" runat="server" ControlToValidate="lstRequestSelectType" ErrorMessage="Please Select Type" Display="none" ValidationGroup="CabinetKeyValidation" />
                                    <ajaxToolkit:ValidatorCalloutExtender ID="vceRequestSelectType" runat="Server" TargetControlID="rfvRequestSelectType" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
                                 </td> 
                                   <td>
                                    <asp:DropDownList ID="lstRequestSelectLocation"  runat="server" class="cssDropdown" style="width:100%;"  OnDataBound="lstRequestSelectLocation_DataBound"   />
                                    <asp:RequiredFieldValidator ID="rfvRequestSelectLocation" runat="server" ControlToValidate="lstRequestSelectLocation" ErrorMessage="Please Select Location" Display="none" ValidationGroup="CabinetKeyValidation" />
                                    <ajaxToolkit:ValidatorCalloutExtender ID="vceRequestSelectLocation" runat="Server" TargetControlID="rfvRequestSelectLocation" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
                                </td>
                                  <td style="width:60px;">
                                    <asp:ImageButton ID = "btnAddNewRow"   runat="server"  ImageUrl="~/images/gridview/add.png"  OnClick="btnHRAddNewRow_Click" CausesValidation="true" ValidationGroup="CabinetKeyValidation" />
                                    <asp:ImageButton ID = "btnCancelNewRow"   runat="server"  ImageUrl="~/images/gridview/cancel.png"  OnClick="btnHRCancelNewRow_Click" CausesValidation="false" />
                                  </td>
                                  
                                </tr></tbody>
                             </table>

                             </asp:Panel>
              
                             <asp:Panel ID="pnlSubscriptionRow" runat="server" Visible="false">

                                   <label style="font-weight: bold;">Subscribed Item</label>
                                    <asp:GridView ID="gvwSubscribedEdit" 
                                        runat="server"
                                        Width="97%"
                                        CellPadding="4"  
                                        PagerSettings-Position="Top"                   
                                        GridLines="Both" 
                                        AllowPaging="False" 
                                        PageSize="10"
                                        AllowSorting="true"
                                        EmptyDataText='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.GridNoRecord, "There is no record found")%>'                                        
                                        AutoGenerateColumns="false"                                                                                 
                                             CssClass="table table-bordered table-condensed table-hover"
                    HeaderStyle-CssClass="cssGridViewHeader"
                    RowStyle-CssClass="cssGridViewRow"
                    AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                    PagerStyle-CssClass="cssGridPager"
                    EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">
                                        <Columns>  
                        
                                            <asp:TemplateField HeaderText="" ItemStyle-Width="40px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                              <ItemTemplate >
                                                  <asp:ImageButton ID = "btnRemoveRequestSubscribed"   runat="server"  ImageUrl="~/images/gridview/delete.png"  OnClick="btnRemoveRequestSubscribed_Click"/>
                                              </ItemTemplate>
                                            </asp:TemplateField> 

                                            <asp:TemplateField HeaderText="Category">
                                                <ItemTemplate>
                                                      <asp:Label ID="lblRequestSubscriptionCategory" runat="server" Text='<%# Bind("Subscription_Category_Description") %>'></asp:Label>     
                                                      <asp:HiddenField ID="hdRequestSubscriptionCategory" runat="server" Value='<%# Bind("Subscription_Category_ID") %>'/>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="SubCategory">
                                                <ItemTemplate>
                                                      <asp:Label ID="lblRequestSubscriptionSubCategory" runat="server" Text='<%# Bind("Subscription_Subcategory_Description") %>'></asp:Label>     
                                                      <asp:HiddenField ID="hdRequestSubscriptionSubCategory" runat="server" Value='<%# Bind("Subscription_Subcategory_ID") %>'/>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Name of Magazine/Report">
                                                <ItemTemplate>
                                                       <asp:Label ID="lblRequestSubscriptionSubscription" runat="server" Text='<%# Bind("Subscription_Description") %>'></asp:Label>     
                                                      <asp:HiddenField ID="hdRequestSubscriptionSubscription" runat="server" Value='<%# Bind("Subscription_ID") %>'/>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                        </Columns>
                                   </asp:GridView>

                                   <label style="font-weight: bold;">New Subscription Item</label>

                                   <asp:GridView ID="gvwSubscriptionEdit" 
                                        runat="server"
                                        OnRowDataBound="gvwSubscriptionEdit_RowDataBound"
                                        Width="97%"
                                        CellPadding="4"  
                                        PagerSettings-Position="Top"                   
                                        GridLines="Both" 
                                        AllowPaging="False" 
                                        PageSize="10"
                                        AllowSorting="true"
                                        EmptyDataText='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.GridNoRecord, "There is no record found")%>'                                        
                                        AutoGenerateColumns="false"                                                                                 
                                             CssClass="table table-bordered table-condensed table-hover"
                    HeaderStyle-CssClass="cssGridViewHeader"
                    RowStyle-CssClass="cssGridViewRow"
                    AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                    PagerStyle-CssClass="cssGridPager"
                    EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">
                                        <Columns>  
                        
                                            <asp:TemplateField HeaderText="" ItemStyle-Width="40px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                              <ItemTemplate >
                                                  <asp:ImageButton ID = "btnRemoveRequestSubscription"   runat="server"  ImageUrl="~/images/gridview/delete.png"  OnClick="btnRemoveRequestSubscription_Click" RowIndex='<%#Container.DisplayIndex%>'   />
                                              </ItemTemplate>
                                            </asp:TemplateField> 

                                            <asp:TemplateField HeaderText="Category">
                                                <ItemTemplate>
                                                         <asp:Label ID="lblRequestSubscriptionCategory" runat="server" Text='<%# Bind("Subscription_Category_Description") %>'></asp:Label> 
                                                      <asp:DropDownList ID="lstRequestSubscriptionCategory"  runat="server" AutoPostBack="True" OnSelectedIndexChanged="lstRequestSubscriptionCategory_SelectedIndexChanged" class="cssDropdown"/>                                      
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="SubCategory">
                                                <ItemTemplate>
                                                       <asp:Label ID="lblRequestSubscriptionSubCategory" runat="server" Text='<%# Bind("Subscription_Subcategory_Description") %>'></asp:Label>  
                                                      <asp:DropDownList ID="lstRequestSubscriptionSubCategory"  runat="server"  AutoPostBack="True" OnSelectedIndexChanged="lstRequestSubscriptionSubCategory_SelectedIndexChanged"  class="cssDropdown"/>  
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Name of Magazine/Report">
                                                <ItemTemplate>
                                                        <asp:Label ID="lblRequestSubscriptionSubscription" runat="server" Text='<%# Bind("Subscription_Description") %>'></asp:Label>   
                                                      <asp:DropDownList ID="lstRequestSubscriptionName"  runat="server" class="cssDropdown"/> 
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Action" ItemStyle-Width="50px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                                <ItemTemplate>   
                                                    <asp:Label ID="lblRequestSubscriptionAction" runat="server" Text='<%# Bind("Action") %>'></asp:Label>
                                                    <asp:ImageButton ID = "btnAddRequestSubscription"   runat="server"  ImageUrl="~/images/gridview/add.png"  OnClick="btnAddRequestSubscription_Click"  Visible="false"   />
                                                </ItemTemplate>
                                            </asp:TemplateField> 

                                        </Columns>
                                </asp:GridView>

                             </asp:Panel>

                             <br />
                      </ItemTemplate>
                    </asp:TemplateField> 
                   
                  </Columns>  
                </UserDefined:CustomGridview>
              </div>             
            </div>
            <div class="row">
              <div class="col-12">
                <asp:Label       ID="lblHRRemarks"     runat="server" Text="Remarks"  CssClass="form-label" />
                <asp:TextBox      ID="txtHRRemarks"  runat="server" Height="40px"  MaxLength="1000" CssClass="form-control input"   />
              </div>
            </div>
         
           
        </ContentTemplate>
        </ajaxToolkit:TabPanel>
        <ajaxToolkit:TabPanel ID="tpCS" runat="server" HeaderText="Corp Secretary Item Request" Width="100%">
          <ContentTemplate>
          <table>
            <tr>
              <td valign="top">
                <UserDefined:CustomGridview id="gvwCSLeft" runat="server" 
                  BorderStyle="None"
                  CellPadding="0"  
                  PagerSettings-Position="Top"                   
                  GridLines="None"  
                  AllowPaging="False" 
                  PageSize="10"
                  DataKeyNames="Category_Code" 
                  AllowSorting="true"
                  EmptyDataText=""  
                  ShowHeader="false"                                         
                  AutoGenerateColumns="false"                                                                                 
                  width="95%"
                  OnRowDataBound="Item_RowDataBound"
                  
                  >            
                  <Columns>
                    <asp:TemplateField  >

                      <ItemTemplate >
                          <asp:HiddenField ID="txtItemCategoryCode"  runat="server" Value='<%# Bind("Category_Code") %>' />
                          <asp:HiddenField ID="txtItemFormCode"  runat="server" Value='<%# Bind("ItemForm_Code") %>' />
                          <asp:HiddenField ID="txtItemColumnCode"  runat="server" Value='<%# Bind("ItemColumn_Code") %>' />
                          <asp:HiddenField ID="txtControlTypeCode"  runat="server" Value='<%# Bind("ControlType_Code") %>' />
                          <asp:HiddenField ID="txtItemProviderCode"  runat="server" Value='<%# Bind("ItemProvider_Code") %>' />
                          <asp:Label       ID="lblCategoryDesc"     runat="server" Text='<%# Bind("Category_Desc") %>'  CssClass="cssScreenTitle" />
                          <asp:button ID="btnAddRow" runat="server" OnClick="btnAddRow_Click" visible="false" Text="Add New" CssClass="cssButton"  CausesValidation="false"/>
                          <br />
                          <asp:Label       ID="lblExternalRemarks"     runat="server" Text='<%# Bind("Category_Remark_External") %>'  />
                          <br />
                          <UserDefined:CustomGridview id="gvwItemDetails" runat="server" 
                              BorderStyle="None"
                              CellPadding="0"  
                              PagerSettings-Position="Top"                   
                              GridLines="None"  
                              AllowPaging="False" 
                              PageSize="10"
                              DataKeyNames="Item_Code" 
                              AllowSorting="true"
                              EmptyDataText=""  
                              ShowHeader="true"                                         
                              AutoGenerateColumns="false"                                                                                 
                              width="100%"
                              OnRowDataBound="ItemDetails_RowDataBound">            
                              <Columns>
                                <asp:TemplateField HeaderText="" visible="false" ItemStyle-Width="40px">
                                  <ItemTemplate >
                                    <asp:HiddenField ID="txtRequestItemAction"  runat="server" Value='<%# Bind("RequestItemAction_Code") %>' />
                                    <asp:CheckBox ID="chkRequest"  runat="server" OnCheckedChanged="chkRequest_CheckedChanged" AutoPostBack="true"  />
                                    <asp:CheckBox ID="chkRevoke"  runat="server"  visible="false"/>
                                  </ItemTemplate>
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText=""  visible="false" >
                                  <ItemTemplate >
                                      <asp:DropDownList ID="lstRequestCompany"  runat="server" class="cssDropdown" Width="150px" AutoPostBack="True" OnDataBound="lstRequestCompany_DataBound"   />
                                      <asp:DropDownList ID="lstRequestBank"  runat="server"  class="cssDropdown" Width="150px" AutoPostBack="True" OnDataBound="lstRequestBank_DataBound"   />
                                  </ItemTemplate>
                                </asp:TemplateField>                                 
                                <asp:TemplateField HeaderText=""  visible="false" ItemStyle-Width="60px">
                                  <ItemTemplate >
                                      
                                    <asp:Label ID="lblRequestAction" runat="server"></asp:Label>
                                  </ItemTemplate>
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="Item"  visible="false" ItemStyle-Width="300px"  HeaderStyle-HorizontalAlign ="Left" >

                                  <ItemTemplate >
                                      <asp:ImageButton ID="btnAttachmentView" runat="server" ImageUrl="~/images/icons/iconAttach.png" />
                                             <asp:HiddenField ID="hdAttachement"  runat="server" Value='<%# Bind("HasItemAttachment") %>' />
                                        <asp:HiddenField ID="hdRemark_External"  runat="server" Value='<%# Bind("Remark_External") %>' />
                                      <asp:HiddenField ID="txtItemCode"  runat="server" Value='<%# Bind("Item_Code") %>' />
                                      <asp:Label       ID="lblItemDesc"  runat="server" Text='<%# Bind("Item_Desc") %>' CssClass="cssLabel"   />
                                  </ItemTemplate>
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="Quantity"  visible="false"  HeaderStyle-HorizontalAlign ="Left" >
                                  <ItemTemplate >
                                       <asp:TextBox      ID="txtQuantity"  runat="server" Width="60px" CssClass="cssTextBox" Text='<%# Bind("Quantity") %>'/>
                                       <asp:RangeValidator ID="rvdQuantity" runat="server" ControlToValidate="txtQuantity" ErrorMessage="Please enter Quantity between 1 and 999" MaximumValue="999" MinimumValue="0.001" Type="Double" Display="none" Enabled="false"/>
                                       <ajaxToolkit:ValidatorCalloutExtender ID="vceQuantity" runat="Server" TargetControlID="rvdQuantity" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
                                  </ItemTemplate>                                  
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="Remarks" HeaderStyle-HorizontalAlign ="Left"   visible="false">
                                  <ItemTemplate >
                                      <asp:TextBox      ID="txtRemarks"  runat="server" Width="180px" CssClass="cssTextBox" Text='<%# Bind("Remark") %>' MaxLength="8000" ToolTip='<%# Bind("Remark") %>'/>
                                  </ItemTemplate>                                
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText=""  visible="false">
                                  <ItemTemplate >
                                  
                                      <asp:DropDownList ID="lstRemarks"  runat="server" Width="180px" OnDataBound="lstRemarks_DataBound" />
                                  </ItemTemplate>                                
                                </asp:TemplateField>                                
                              </Columns>  
                            </UserDefined:CustomGridview>
                           <br />
                      </ItemTemplate>
                    </asp:TemplateField> 
                   
                  </Columns>  
                </UserDefined:CustomGridview>
               
              </td>
              <td width="550px" valign="top">
                 <UserDefined:CustomGridview id="gvwCSRight" runat="server" 
                  BorderStyle="None"
                  CellPadding="0"  
                  PagerSettings-Position="Top"                   
                  GridLines="None"  
                  AllowPaging="False" 
                  PageSize="10"
                  DataKeyNames="Category_Code" 
                  AllowSorting="true"
                  EmptyDataText=""  
                  ShowHeader="false"                                         
                  AutoGenerateColumns="false"                                                                                 
                  width="95%"
                  OnRowDataBound="Item_RowDataBound"
                  
                  >            
                  <Columns>
                    <asp:TemplateField  >

                      <ItemTemplate >
                          <asp:HiddenField ID="txtItemCategoryCode"  runat="server" Value='<%# Bind("Category_Code") %>' />
                          <asp:HiddenField ID="txtItemFormCode"  runat="server" Value='<%# Bind("ItemForm_Code") %>' />
                          <asp:HiddenField ID="txtItemColumnCode"  runat="server" Value='<%# Bind("ItemColumn_Code") %>' />
                          <asp:HiddenField ID="txtControlTypeCode"  runat="server" Value='<%# Bind("ControlType_Code") %>' />
                          <asp:HiddenField ID="txtItemProviderCode"  runat="server" Value='<%# Bind("ItemProvider_Code") %>' />
                          <asp:Label       ID="lblCategoryDesc"     runat="server" Text='<%# Bind("Category_Desc") %>'  CssClass="cssScreenTitle" />
                          <asp:button ID="btnAddRow" runat="server" OnClick="btnAddRow_Click" visible="false" Text="Add New" CssClass="cssButton"  CausesValidation="false"/>
                          <br />
                          <asp:Label       ID="lblExternalRemarks"     runat="server" Text='<%# Bind("Category_Remark_External") %>'  />
                          <br />
                          
                                                            
                          <UserDefined:CustomGridview id="gvwItemDetails" runat="server" 
                              BorderStyle="None"
                              CellPadding="0"  
                              PagerSettings-Position="Top"                   
                              GridLines="None"  
                              AllowPaging="False" 
                              PageSize="10"
                              DataKeyNames="Item_Code" 
                              AllowSorting="true"
                              EmptyDataText=""  
                              ShowHeader="true"                                         
                              AutoGenerateColumns="false"                                                                                 
                              width="100%"
                              OnRowDataBound="ItemDetails_RowDataBound">            
                              <Columns>
                                <asp:TemplateField HeaderText="" visible="false" ItemStyle-Width="40px">
                                  <ItemTemplate >
                                    <asp:HiddenField ID="txtRequestItemAction"  runat="server" Value='<%# Bind("RequestItemAction_Code") %>' />
                                    <asp:CheckBox ID="chkRequest"  runat="server" OnCheckedChanged="chkRequest_CheckedChanged" AutoPostBack="true"  />
                                    <asp:CheckBox ID="chkRevoke"  runat="server"  visible="false"/>
                                  </ItemTemplate>
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText=""  visible="false" >
                                  <ItemTemplate >
                                      <asp:DropDownList ID="lstRequestCompany"  runat="server" style="display: none" class="cssDropdown" Width="150px" AutoPostBack="True" OnDataBound="lstRequestCompany_DataBound"   />
                                      <asp:Label ID="lblCustomDesc" runat="server" Text='<%# Bind("Item_Code") %>'></asp:Label>
                                      
                                      <asp:DropDownList ID="lstRequestBank"  runat="server" style="display: none" class="cssDropdown" Width="150px" AutoPostBack="True" OnDataBound="lstRequestBank_DataBound"   />
                                  </ItemTemplate>
                                </asp:TemplateField>                                 
                                <asp:TemplateField HeaderText=""  visible="false" ItemStyle-Width="60px">
                                  <ItemTemplate >
                                      
                                    <asp:Label ID="lblRequestAction" runat="server"></asp:Label>
                                  </ItemTemplate>
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="Item"  visible="false" ItemStyle-Width="300px"  HeaderStyle-HorizontalAlign ="Left" >

                                  <ItemTemplate >
                                       <asp:ImageButton ID="btnAttachmentView" runat="server" ImageUrl="~/images/icons/iconAttach.png" />
                                             <asp:HiddenField ID="hdAttachement"  runat="server" Value='<%# Bind("HasItemAttachment") %>' />
                                        <asp:HiddenField ID="hdRemark_External"  runat="server" Value='<%# Bind("Remark_External") %>' />
                                      <asp:HiddenField ID="txtItemCode"  runat="server" Value='<%# Bind("Item_Code") %>' />
                                      <asp:Label       ID="lblItemDesc"  runat="server" Text='<%# Bind("Item_Desc") %>' CssClass="cssLabel"   />
                                  </ItemTemplate>
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="Quantity"  visible="false"  HeaderStyle-HorizontalAlign ="Left" >
                                  <ItemTemplate >
                                       <asp:TextBox      ID="txtQuantity"  runat="server" Width="60px" CssClass="cssTextBox" Text='<%# Bind("Quantity") %>'/>
                                       <asp:RangeValidator ID="rvdQuantity" runat="server" ControlToValidate="txtQuantity" ErrorMessage="Please enter Quantity between 1 and 999" MaximumValue="999" MinimumValue="0.001" Type="Double" Display="none" Enabled="false"/>
                                       <ajaxToolkit:ValidatorCalloutExtender ID="vceQuantity" runat="Server" TargetControlID="rvdQuantity" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
                                  </ItemTemplate>                                  
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="Remarks" HeaderStyle-HorizontalAlign ="Left"   visible="false">
                                  <ItemTemplate >
                                      <asp:TextBox      ID="txtRemarks"  runat="server" Width="180px" CssClass="cssTextBox" Text='<%# Bind("Remark") %>' MaxLength="8000" ToolTip='<%# Bind("Remark") %>'/>
                                  </ItemTemplate>                                
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText=""  visible="false">
                                  
                                  <ItemTemplate >
                                  
                                      <asp:DropDownList ID="lstRemarks"  runat="server" Width="180px" OnDataBound="lstRemarks_DataBound" />
                                  </ItemTemplate>                                
                                </asp:TemplateField>                                
                              </Columns>  
                            </UserDefined:CustomGridview>

                           
                         
                   
                           
                           <UserDefined:CustomGridview id="gvwCustom" runat="server" 
                              BorderStyle="None"
                              CellPadding="0"  
                              PagerSettings-Position="Top"                   
                              GridLines="None"  
                              AllowPaging="False" 
                              PageSize="10"
                              DataKeyNames="Item_Code" 
                              AllowSorting="true"
                              EmptyDataText=""  
                              ShowHeader="true"                                         
                              AutoGenerateColumns="false"                                                                                 
                              width="100%"
                              >            
                              <Columns>
                                <asp:TemplateField HeaderText=""   >
                                  <ItemTemplate >
                                      <asp:HiddenField ID="txtCustomCode" runat="server" Value='<%# Bind("Item_Code") %>'></asp:HiddenField>
                                      <asp:Label ID="lblCustomDesc" runat="server" Text='<%# Bind("Item_Desc") %>'></asp:Label>
                                  </ItemTemplate>
                                </asp:TemplateField>        
                                <asp:TemplateField HeaderText=""   >
                                  <ItemTemplate>
                                      <asp:ImageButton ID = "btnDeleteRow"   runat="server"  ImageUrl="~/images/gridview/delete.png"  OnClick="btnDeleteRow_Click" CausesValidation="false" />
                                  </ItemTemplate>
                                </asp:TemplateField>                         
                              </Columns>  
                            </UserDefined:CustomGridview>
                            
                             <asp:Panel ID="pnlNewRow" runat="server" Visible="false">
                             <table>
                                <tr>
                                  <td>
                                    <asp:DropDownList ID="lstRequestSelectCompany"  runat="server" class="cssDropdown" Width="150px" AutoPostBack="True" OnDataBound="lstRequestSelectCompany_DataBound" OnSelectedIndexChanged="lstRequestSelectCompany_SelectedIndexChanged"   />
                                    <asp:RequiredFieldValidator ID="rfvRequestSelectCompany" runat="server" ControlToValidate="lstRequestSelectCompany" ErrorMessage="Please Select Company" Display="none" ValidationGroup="BankTokenValidation" />
                                    <ajaxToolkit:ValidatorCalloutExtender ID="vceRequestSelectCompany" runat="Server" TargetControlID="rfvRequestSelectCompany" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
                                </td>
                                  <td>
                                    <asp:DropDownList ID="lstRequestSelectBank"  runat="server"  class="cssDropdown" Width="150px" AutoPostBack="True" OnDataBound="lstRequestSelectBank_DataBound" OnSelectedIndexChanged="lstRequestSelectBank_SelectedIndexChanged"  />
                                    <asp:RequiredFieldValidator ID="rfvRequestSelectBank" runat="server" ControlToValidate="lstRequestSelectBank" ErrorMessage="Please Select Bank" Display="none" ValidationGroup="BankTokenValidation" />
                                    <ajaxToolkit:ValidatorCalloutExtender ID="vceRequestSelectBank" runat="Server" TargetControlID="rfvRequestSelectBank" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
                                 </td>
                                  <td>
                                    <asp:DropDownList ID="lstSelectRemarks"  runat="server" class="cssDropdown" Width="180px" OnDataBound="lstSelectRemarks_DataBound" />
                                    <asp:RequiredFieldValidator ID="rfvRequestSelectRemarks" runat="server" ControlToValidate="lstSelectRemarks" ErrorMessage="Please Select Rights" Display="none" ValidationGroup="BankTokenValidation" />
                                    <ajaxToolkit:ValidatorCalloutExtender ID="vceRequestSelectRemarks" runat="Server" TargetControlID="rfvRequestSelectRemarks" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
                                 </td>
                                  <td>
                                    <asp:ImageButton ID = "btnAddNewRow"   runat="server"  ImageUrl="~/images/gridview/add.png"  OnClick="btnAddNewRow_Click" CausesValidation="true" ValidationGroup="BankTokenValidation" />
                                    <asp:ImageButton ID = "btnCancelNewRow"   runat="server"  ImageUrl="~/images/gridview/cancel.png"  OnClick="btnCancelNewRow_Click" CausesValidation="false" />
                                  </td>
                                  
                                </tr>
                             </table>
                             </asp:Panel>
             <br />
                                
                              
                           
                      </ItemTemplate>
                    </asp:TemplateField> 
                   
                  </Columns>  
                </UserDefined:CustomGridview>

              </td>             
            </tr>
                        <tr>
              <td colspan="2" >
                <UserDefined:ItemRequestBankToken        id="ctrItemRequestBankToken" Hide_Button="false"  Lock_Mode="true"       runat="server" Visible="false" />  
              </td>
            </tr>

          
            <tr>
              <td colspan="2">
                <asp:Label       ID="lblCSRemarks"     runat="server" Text="Remarks"  CssClass="cssScreenTitle" />
              </td>
            </tr>
            <tr>
              <td colspan="2">
                <asp:TextBox      ID="txtCSRemarks"  runat="server" Width="1100px" Height="40px" MaxLength="8000"  />
              </td>
            </tr>
          </table>   
        </ContentTemplate>
        </ajaxToolkit:TabPanel>
                    
    </ajaxToolkit:TabContainer>
                </asp:View>
                <asp:View runat="server" ID="vwNewBankTokenScreen">
                    <table width="100%">
                        <tr>
                            <td colspan="2" width="100%">
                                <asp:Label  ID="lblExistingBankToken" runat="server" CssClass="cssScreenTitle" Text="Existing Bank Token"    />
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2"><%--  <asp:UpdatePanel ID="udpExistingBankToken" runat="server" UpdateMode="Conditional" >
                <ContentTemplate> --%>
                                <UserDefined:CustomGridview id="gvwExistingBankToken" runat="server" 
                         
                                CellPadding="4"  
                                PagerSettings-Position="Top"                   
                                GridLines="Both" 
                                AllowPaging="true"
                                PageSize="10"
                                DataKeyNames="BankToken_SysNo,BankToken_GroupDetail_SysNo,BankToken_AccessRight_Code" 
                                AllowSorting="true"
                                EmptyDataText='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.GridNoRecord, "There is no record found")%>'
                                AutoGenerateColumns="false"                                                                                 
                                CssClass="table table-bordered table-condensed table-hover"
                                HeaderStyle-CssClass="cssGridViewHeader"
                                RowStyle-CssClass="cssGridViewRow"
                                AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                                PagerStyle-CssClass="cssGridPager"
                                EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                                OnSorting="gvwExistingBankToken_Sort"
                                OnPageIndexChanging="gvwExistingBankToken_PageIndexChanging"
                                OnPageIndexChanged="gvwExistingBankToken_PageIndexChanged"
                                OnRowDataBound="gvwExistingBankToken_RowDataBound" >            
                    <Columns>
                      <asp:TemplateField HeaderText="Bank Token Serial No" SortExpression="BankToken_RefNo" ItemStyle-Width ="120px" >
                        <ItemTemplate >
                            <asp:Label       ID="lblBankTokenSerialNo"  runat="server" Text='<%# Eval("BankToken_RefNo") %>'   Width="120px"   />
                        </ItemTemplate>
                      </asp:TemplateField>
                      <asp:TemplateField HeaderText="Company"  SortExpression="BankToken_Company_Desc" ItemStyle-Width ="230px">
                        <ItemTemplate >
                            <asp:Label       ID="lblExistingBankTokenCompany"     runat="server" Text='<%# Eval("BankToken_Company_Desc")%>'      Width="230px"   />
              
                        </ItemTemplate>
                      </asp:TemplateField>  
                      <asp:TemplateField HeaderText="Bank" SortExpression="BankToken_Bank_Desc" ItemStyle-Width ="130px">
                        <ItemTemplate >
                            <asp:Label       ID="lblExistingBankTokenBank"     runat="server"  Text='<%# Eval("BankToken_Bank_Desc")%>'      Width="130px"  ToolTip="" />
                            <asp:HiddenField ID="txtExistingBankTokenSysNo"     runat="server"  Value='<%# Eval("BankToken_SysNo")%>'/>
                            <asp:HiddenField ID="txtExistingBankTokenGroupDetailSysNo"     runat="server"  Value='<%# Eval("BankToken_GroupDetail_SysNo")%>'/>
                            <asp:HiddenField ID="txtExistingBankTokenBankCode"     runat="server"  Value='<%# Eval("BankToken_Bank_Code")%>'/>
                            <asp:HiddenField ID="txtExistingBankTokenLocationCode"     runat="server"  Value='<%# Eval("BankToken_BankLocation_Code")%>'/>
                            <asp:HiddenField ID="txtExistingBankTokenCompanyCode"     runat="server"  Value='<%# Eval("BankToken_Company_Code")%>'/>
                            <asp:HiddenField ID="txtExistingBankTokenAccessRightCode"     runat="server"  Value='<%# Eval("BankToken_AccessRight_Code")%>'/>
                            <asp:HiddenField ID="txtBankToken_Request_Type"     runat="server"  Value='<%# Eval("BankToken_Request_Type")%>'/>
                            <asp:HiddenField ID="txtExistingBankTokenActionCode"     runat="server"  Value='<%# Eval("BankToken_Action_Code")%>'/>
                            <asp:HiddenField ID="txtExistingBankTokenCompanyGroupCode"     runat="server"  Value='<%# Eval("BankToken_CompanyGroup_Code")%>'/>

                        </ItemTemplate>
                      </asp:TemplateField> 
                      <asp:TemplateField HeaderText="Bank Location" SortExpression="BankToken_BankLocation_Desc" ItemStyle-Width ="80px" >
                        <ItemTemplate >
                            <asp:Label       ID="lblExistingBankTokenLocation"  runat="server" Text='<%# Eval("BankToken_BankLocation_Desc") %>'   Width="80px"   />
                        </ItemTemplate>
                      </asp:TemplateField> 
                     

                      <asp:TemplateField HeaderText="Current Access"  SortExpression="BankToken_AccessRight_Desc" ItemStyle-Width ="100px">
                        <ItemTemplate >
                            <asp:Label       ID="lblExistingBankTokenAcccessRight"     runat="server" Text='<%# Eval("BankToken_AccessRight_Desc")%>'      Width="100px"   />
              
                        </ItemTemplate>
                      </asp:TemplateField> 

                        <asp:TemplateField HeaderText="Bank Token Type" SortExpression="" ItemStyle-Width ="100px" >

                        <ItemTemplate >
                               <asp:Label       ID="lblExistingBankToken_Request_Type"     runat="server" Text='<%# Eval("BankToken_Request_Type")%>'      Width="100px"   />
                        </ItemTemplate>
                      </asp:TemplateField> 
                      
                      <asp:TemplateField HeaderText="Action" ItemStyle-Width ="80px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" >
                        <ItemTemplate >
                          <asp:Button ID="btnRemoveExistingBankToken" Text ="Remove" runat="server" CssClass="cssButton" OnClick="btnRemoveExistingBankToken_Click"></asp:Button>
                         
                        </ItemTemplate>
                      </asp:TemplateField> 
          
                    </Columns>  
                  </UserDefined:CustomGridview>
                                <%--  </ContentTemplate>
            
            </asp:UpdatePanel>  --%></td>
                        </tr>
                        <br />
                        <tr>
                            <td>
                                <asp:Label       ID="lblBankTokenRequestDetails"     runat="server" CssClass="cssScreenTitle" Text="Bank Token Request Details"    />
                            </td>
                            <td align="right">
                                <asp:Button runat="server" ID="btnSelectBankToken" CssClass="cssButtonSemiLong" OnClick="btnSelectBankToken_Click" Text="Select Bank Token" />
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <asp:UpdatePanel runat="server" ID="udpBankTokenRequestDetail" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <UserDefined:CustomGridview id="gvwBankTokenRequestDetail" runat="server" 
                                CellPadding="4"  
                                PagerSettings-Position="Top"                   
                                GridLines="Both" 
                                AllowPaging="False" 
                                PageSize="10"
                                DataKeyNames="BankToken_GroupDetail_SysNo" 
                                AllowSorting="true"
                                EmptyDataText='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.GridNoRecord, "There is no record found")%>'
                                AutoGenerateColumns="false"                                                                                 
                                 CssClass="table table-bordered table-condensed table-hover"
                                HeaderStyle-CssClass="cssGridViewHeader"
                                RowStyle-CssClass="cssGridViewRow"
                                AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                                PagerStyle-CssClass="cssGridPager"
                                EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                                OnDataBound="gvwBankTokenRequestDetail_DataBound"
                                OnRowDataBound="gvwBankTokenRequestDetail_RowDataBound">            
                    <Columns>
                     <asp:TemplateField HeaderText="" ItemStyle-Width="60px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                      <ItemTemplate >
                          <asp:ImageButton ID = "btnRemoveBankTokenRequestDetail"   runat="server"  ImageUrl="~/images/gridview/delete.png"  OnClick="btnRemoveBankTokenRequestDetail_Click"   />
                      </ItemTemplate>
                    </asp:TemplateField> 
                      <asp:TemplateField HeaderText="Company"  SortExpression="" ItemStyle-Width ="250px">
                        <ItemTemplate >
                            <asp:Label       ID="lblBankTokenCompany"     runat="server" Text='<%# Eval("BankToken_Company_Desc")%>'      Width="250px"   />
                           <asp:HiddenField       ID="txtBankTokenCompanyCode"     runat="server"  Value='<%# Eval("BankToken_Company_Code")%>'     />
              
                        </ItemTemplate>
                      </asp:TemplateField> 
                      <asp:TemplateField HeaderText="Bank" SortExpression="" ItemStyle-Width ="130px">
                        <ItemTemplate >
                            <asp:Label       ID="lblBankTokenBank"     runat="server"  Text='<%# Eval("BankToken_Bank_Desc")%>'      Width="130px"  ToolTip="" />
                           <asp:HiddenField       ID="txtBankTokenBankCode"     runat="server"  Value='<%# Eval("BankToken_Bank_Code")%>'     />
                          <asp:HiddenField       ID="txtBankTokenGroupDetailSysNo"     runat="server"  Value='<%# Eval("BankToken_GroupDetail_SysNo")%>'     />
                        </ItemTemplate>
                      </asp:TemplateField> 
                      <asp:TemplateField HeaderText="Bank Location" SortExpression="" ItemStyle-Width ="150px" >
                        <ItemTemplate >
                            <asp:Label       ID="lblBankTokenLocation"  runat="server" Text='<%# Eval("BankToken_BankLocation_Desc") %>'   Width="150px"   />
                           <asp:HiddenField       ID="txtBankTokenLocationCode"     runat="server"  Value='<%# Eval("BankToken_BankLocation_Code")%>'     />
                        </ItemTemplate>
                      </asp:TemplateField> 
                      <asp:TemplateField HeaderText="Bank Token Type" SortExpression="" ItemStyle-Width ="150px" >
                        <ItemTemplate >
                            <asp:Label       ID="lblBankToken_Request_Type"  runat="server" Text='<%# Eval("BankToken_Request_Type") %>'   Width="100px"   />
                           <asp:HiddenField       ID="txtBankToken_Request_Type"     runat="server"  Value='<%# Eval("BankToken_Request_Type")%>'     />
                        </ItemTemplate>
                      </asp:TemplateField> 
                     
                      <asp:TemplateField HeaderText="Action"  SortExpression="" ItemStyle-Width ="150px">
                        <ItemTemplate >
                            <asp:Label       ID="lblBankTokenAction"     runat="server" Text='<%# Eval("BankToken_Action_Desc") + " " + Eval("BankToken_AccessRight_Desc")%>'      Width="150px"   />
                            <asp:HiddenField       ID="lblBankTokenActionCode"     runat="server"  Value='<%# Eval("BankToken_AccessRight_Code")%>'     />
                        </ItemTemplate>
                      </asp:TemplateField> 
                    <%--  
                      <asp:TemplateField HeaderText="Modify" ItemStyle-Width ="60px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" >
                        <ItemTemplate >
                          
                         <asp:HyperLink ID="btnView" Text="Modify" runat="server" Font-Underline="true" NavigateUrl='<%# "~/RequestItemEntry.aspx?t=ITEM&id=" + Eval("Request_Sys_No") + "&type=O&eid=" + Eval("Emp_ID") %>'></asp:HyperLink>
        
                        </ItemTemplate>
                      </asp:TemplateField> 
          --%>
                    </Columns>  
                  </UserDefined:CustomGridview>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                                <asp:Button runat="server" ID="btnPopupBankTokenGroupSelection" style="display: none" />
                                <ajaxtoolkit:ModalPopupExtender    ID="mpeBankTokenGroupSelection"  runat="server" TargetControlID="btnPopupBankTokenGroupSelection" PopupControlID="pnlBankTokenGroupSelection"  BackgroundCssClass="cssPopupModalBackground" />
                                <asp:Panel ID="pnlBankTokenGroupSelection" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none">
                                    <asp:UpdatePanel runat="server" ID="udpBankTokenGroupDetails" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <div class="modal-content rounded-0" style="height: 100%;">
                                                <div class="modal-header">
                                                    <asp:Image runat="server" ID="Image2" ImageUrl="~/images/icons/iconInformation.gif" Style="display:none" />
                                                    <asp:Label runat="server" ID="lblBankTokenGroupSelectionTitle" CssClass="cssScreenTitle" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.BankTokenGroupSelection, "Bank Token Group Selection")%>'/>
                                                </div>
                                                <div class="modal-body modal-scroll">
                                                    <div class="container-fluid">
                                                        <asp:Panel ID="Panel2" runat="server">
                                                            <div class="row">
                                                                <div class="col-12 col-md-6 col-lg-4">
                                                                    <asp:label ID="LblBankTokenRequestType" runat="server" Text="Request Type" CssClass="cssLabel"/>
                                                                    <asp:DropDownList ID="lstBankTokenRequestType" runat="server" Enabled="true"   Width="204px" class="cssDropdown"  >
                                                                        <asp:ListItem Text= "Non-Payroll" Value="Non-Payroll"></asp:ListItem>
                                                                      
                                                                        <asp:ListItem Text= "Payroll" Value="Payroll"></asp:ListItem>                                                                       
                                                                    </asp:DropDownList>
                                                                </div>
                                                            </div>
                                                        </asp:Panel>
                                                        <asp:Panel ID="pnlBankTokenSearchGroupFilter" runat="server">
                                                            <div class="row">
                                                                <div class="col-12 col-md-6 col-lg-4">
                                                                    <asp:label ID="lblBankTokenGroupID" runat="server" Text="Group ID" CssClass="cssLabel"/>
                                                                    <asp:DropDownList ID="lstBankTokenGroupID" runat="server" Enabled="true"  DataSourceID="dtsMasterBankTokenGroup"  DataTextField="Description" DataValueField="Code" Width="204px" class="cssDropdown" OnDataBound="lstBankTokenGroupID_DataBound" OnSelectedIndexChanged="lstBankTokenGroupID_SelectedIndexChanged" AutoPostBack="true" />
                                                                    <asp:Label ID="lblBankTokenGroupIDValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                                                                </div>
                                                            </div>
                                                        </asp:Panel>
                                                        <asp:Panel ID="pnlBankTokenSearchCompanyFilter" runat="server" Visible="false">
                                                            <div class="row">
                                                                <div class="col-12 col-md-6 col-lg-4">
                                                                    <asp:label ID="lblBankTokenSearchCompany" runat="server" Text="Company" CssClass="cssLabel"/>
                                                                    <asp:DropDownList ID="lstBankTokenSearchCompany" runat="server" Enabled="true"  DataSourceID="dtsMasterBankTokenCompany"  DataTextField="OrgStruct_Description" DataValueField="OrgStruct_Code" Width="400px" class="cssDropdown" OnDataBound="lstBankTokenSearchCompany_DataBound" OnSelectedIndexChanged="lstBankTokenSearchCompany_SelectedIndexChanged" AutoPostBack="true" />
                                                                    <asp:HiddenField ID="txtBankTokenSearchCompanyValue" runat="server" Value ="" />
                                                                    <asp:Label ID="lblBankTokenSearchCompanyValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                                                                </div>
                                                            </div>
                                                        </asp:Panel>
                                                        <asp:Panel ID="pnlBankTokenSearchBankFilter" runat="server" Visible="false">
                                                            <div class="row">
                                                                <div class="col-12 col-md-6 col-lg-4">
                                                                    <asp:label ID="lblBankTokenSearchBank" runat="server" Text="Bank" CssClass="cssLabel"/>
                                                                    <asp:DropDownList ID="lstBankTokenSearchBank" runat="server" Enabled="true"  DataSourceID="dtsMasterBankTokenBank"  DataTextField="Description" DataValueField="Code" Width="400px" class="cssDropdown" OnDataBound="lstBankTokenSearchBank_DataBound" OnSelectedIndexChanged="lstBankTokenSearchBank_SelectedIndexChanged" AutoPostBack="true" />
                                                                    <asp:HiddenField ID="txtBankTokenSearchBankValue" runat="server" Value ="" />
                                                                    <asp:Label ID="lblBankTokenSearchBankValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                                                                </div>
                                                            </div>
                                                        </asp:Panel>
                                                        <div class="row">
                                                            <div class="col-12">
                                                                <UserDefined:CustomGridview id="gvwBankTokenGroupDetails" runat="server" 
                                                            Width="100%"
                                                            CellPadding="4"  
                                                            PagerSettings-Position="Top"                   
                                                            GridLines="Both" 
                                                            AllowPaging="False" 
                                                            PageSize="10"
                                                            DataKeyNames="BankToken_GroupDetail_SysNo" 
                                                            AllowSorting="true"
                                                            EmptyDataText='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.GridNoRecord, "There is no record found")%>'
                                                            AutoGenerateColumns="false"                                                                                 
                                                             CssClass="table table-bordered table-condensed table-hover"
                                                            HeaderStyle-CssClass="cssGridViewHeader"
                                                            RowStyle-CssClass="cssGridViewRow"
                                                            AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                                                            PagerStyle-CssClass="cssGridPager"
                                                            EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                               
                                                            OnRowDataBound="gvwBankTokenGroupDetails_RowDataBound">            
                                                <Columns>
                                                 <asp:TemplateField HeaderText="" ItemStyle-Width="150px" ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Center" >
                                                  <ItemTemplate >
                                                      <asp:Label       ID="lblBankTokenCompany"     runat="server" Text='<%# Eval("BankToken_Company_Desc")%>'      Width="150px"   />
                                                <asp:HiddenField       ID="txtBankTokenCompanyCode"     runat="server"  Value='<%# Eval("BankToken_Company_Code")%>'     />
                          
                                                  </ItemTemplate>
                                                </asp:TemplateField> 
                                                  <asp:TemplateField HeaderText="Bank" SortExpression="" ItemStyle-Width ="130px">
                                                    <ItemTemplate >
                                                        <asp:Label       ID="lblBankTokenBank"     runat="server"  Text='<%# Eval("BankToken_Bank_Desc")%>'      Width="130px"  ToolTip="" />
                                                        <asp:HiddenField       ID="txtBankTokenBankCode"     runat="server"  Value='<%# Eval("BankToken_Bank_Code")%>'     />
                                                       <asp:HiddenField       ID="txtBankTokenGroupDetailSysNo"     runat="server"  Value='<%# Eval("BankToken_GroupDetail_SysNo")%>'     />
                                                      <asp:HiddenField       ID="txtBankTokenCompanyGroupCode"     runat="server"  Value='<%# Eval("BankToken_CompanyGroup_Code")%>'     />
                                                      <asp:HiddenField       ID="txtBankTokenCompanyGroupName"     runat="server"  Value='<%# Eval("BankToken_CompanyGroup_Desc")%>'     />
                          
                                                    </ItemTemplate>
                                                  </asp:TemplateField> 
                                                  <asp:TemplateField HeaderText="Bank Location" SortExpression="" ItemStyle-Width ="80px" >
                                                    <ItemTemplate >
                                                        <asp:Label       ID="lblBankTokenLocation"  runat="server" Text='<%# Eval("BankToken_BankLocation_Desc")%>'   Width="80px"   />
                                                       <asp:HiddenField       ID="txtBankTokenLocationCode"     runat="server"  Value='<%# Eval("BankToken_BankLocation_Code")%>'     />
                           
                                                    </ItemTemplate>
                                                  </asp:TemplateField> 
                     
                                                  <asp:TemplateField HeaderText="Company"  SortExpression="" ItemStyle-Width ="150px"  Visible="false">
                                                    <ItemTemplate >
                            
                                                    </ItemTemplate>
                                                  </asp:TemplateField> 
                                                  <asp:TemplateField HeaderText="Approver"  SortExpression="" ItemStyle-Width ="60px" Visible ="false">
                                                    <ItemTemplate >
                                                        <asp:CheckBox       ID="cbApprover"     runat="server"       Width="60px" OnCheckedChanged ="cbApprover_CheckedChanged" AutoPostBack="true"  />
                                                    </ItemTemplate>
                                                  </asp:TemplateField> 
                                                  <asp:TemplateField HeaderText="Administrator"  SortExpression="" ItemStyle-Width ="60px" Visible ="false">
                                                    <ItemTemplate >
                                                        <asp:CheckBox       ID="cbAdministrator"     runat="server"       Width="60px" OnCheckedChanged ="cbAdministrator_CheckedChanged"  AutoPostBack="true"  />
                                                    </ItemTemplate>
                                                  </asp:TemplateField> 
                                                  <asp:TemplateField HeaderText="Preparer"  SortExpression="" ItemStyle-Width ="60px" Visible ="false">
                                                    <ItemTemplate >
                                                        <asp:CheckBox       ID="cbPreparer"     runat="server"       Width="60px" OnCheckedChanged ="cbPreparer_CheckedChanged"  AutoPostBack="true"   />
                                                    </ItemTemplate>
                                                  </asp:TemplateField> 
                                                  <asp:TemplateField HeaderText="Viewer"  SortExpression="" ItemStyle-Width ="60px" Visible ="false">
                                                    <ItemTemplate >
                                                        <asp:CheckBox       ID="cbViewer"     runat="server"       Width="60px" OnCheckedChanged ="cbViewer_CheckedChanged"  AutoPostBack="true"   />
                                                    </ItemTemplate>
                                                  </asp:TemplateField> 

              
                                                </Columns>  
                                              </UserDefined:CustomGridview>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="modal-footer">
                                                    <div class="mx-auto">
                                                        <asp:Button ID="btnBankTokenGroupSelectionContinue"   runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonContinue, "Continue")%>'  class="cssButton"  onclick="btnBankTokenGroupSelectionContinue_Click" />
                                                        <asp:Button ID="btnBankTokenGroupSelectionCancel"     runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel")%>'    class="cssButton" OnClick="btnBankTokenGroupSelectionCancel_Click" />
                                                    </div>
                                                </div>
                                            </div>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </asp:Panel>
                                <asp:Button runat="server" ID="btnPopupBankTokenRoleDetails" style="display: none" />
                                <ajaxtoolkit:ModalPopupExtender    ID="mpeBankTokenRoleDetails"  runat="server" TargetControlID="btnPopupBankTokenRoleDetails" PopupControlID="pnlBankTokenRoleDetails" BackgroundCssClass="cssPopupModalBackground" />
                                <asp:Panel ID="pnlBankTokenRoleDetails" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none">
                                    <div class="modal-content rounded-0" style="height: 100%;">
                                        <div class="modal-header">
                                            <asp:Image runat="server" ID="Image6" ImageUrl="~/images/icons/iconInformation.gif" Style="display:none" />
                                            <asp:Label runat="server" ID="Label5" Text="Information" CssClass="modal-title" style="display:none;" />
                                            <asp:Label runat="server" ID="lblRoleDetailsTitle" CssClass="modal-title" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.RoleDetails, "Role Details")%>'/>
                                        </div>
                                        <div class="modal-body modal-scroll">
                                            <div class="container-fluid">
                                                <asp:UpdatePanel runat="server" ID="udpPopupBankTokenRoleDetails" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <table  style="width:100%; text-align:left">
                                                            <asp:Repeater runat="server" ID="rptRoleDetails" OnItemDataBound="rptRoleDetails_ItemDataBound">
                                                                <ItemTemplate>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:label ID="lblRoleDetailsGroupIDTitle" runat="server" Text="Group ID" CssClass="cssLabel"/>
                                                                        </td>
                                                                        <td >
                                                                            <asp:label ID="lblRoleDetailsGroupID" runat="server" Text='<%# Eval("BankToken_CompanyGroup_Desc")%>' CssClass="cssLabel"/>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:label ID="lblRoleDetailsBankTitle" runat="server" Text="Bank" CssClass="cssLabel"/>
                                                                        </td>
                                                                        <td >
                                                                            <asp:label ID="lblRoleDetailsBank" runat="server" Text='<%# Eval("BankToken_Bank_Desc")%>' CssClass="cssLabel"/>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:label ID="lblRoleDetailsLocationTitle" runat="server" Text="Bank Location" CssClass="cssLabel"/>
                                                                        </td>
                                                                        <td >
                                                                            <asp:label ID="lblRoleDetailsLocation" runat="server" Text='<%# Eval("BankToken_BankLocation_Desc")%>' CssClass="cssLabel"/>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:label ID="lblRoleDetailsCompanyTitle" runat="server" Text="Company" CssClass="cssLabel"/>
                                                                        </td>
                                                                        <td >
                                                                            <asp:label ID="lblRoleDetailsCompany" runat="server" Text='<%# Eval("BankToken_Company_Desc")%>' CssClass="cssLabel"/>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <UserDefined:CustomGridview id="gvwRoleDetails" runat="server" 
                                                                  Width="100%"
                                                                  CellPadding="4"  
                                                                  PagerSettings-Position="Top"                   
                                                                  GridLines="Both" 
                                                                  AllowPaging="False" 
                                                                  PageSize="10"
                                                                  DataKeyNames="Employee_ID" 
                                                                  AllowSorting="true"
                                                                  EmptyDataText='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.GridNoRecord, "There is no record found")%>'
                                                                  AutoGenerateColumns="false"                                                                                 
                                                                  CssClass="table table-bordered table-condensed table-hover"
                                                                    HeaderStyle-CssClass="cssGridViewHeader"
                                                                    RowStyle-CssClass="cssGridViewRow"
                                                                    AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                                                                    PagerStyle-CssClass="cssGridPager"
                                                                    EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                                     
                                                                  OnRowDataBound="gvwRoleDetails_RowDataBound">            
                                                      <Columns>
                   
                                                        <asp:TemplateField HeaderText="Employee Name" SortExpression="" ItemStyle-Width ="120px">
                                                          <ItemTemplate >
                                                              <asp:Label       ID="lblEmployeeName"     runat="server"  Text='<%# Eval("Employee_Name")%>'      Width="120px"  ToolTip="" />
                           
                                                          </ItemTemplate>
                                                        </asp:TemplateField> 
                                                        <asp:TemplateField HeaderText="Employee ID" SortExpression="" ItemStyle-Width ="80px" >
                                                          <ItemTemplate >
                                                              <asp:Label       ID="lblEmployeeID"  runat="server" Text='<%# Eval("Employee_ID")%>'   Width="80px"   />
                                                          </ItemTemplate>
                                                        </asp:TemplateField> 
                     
                                                        <asp:TemplateField HeaderText="Role"  SortExpression="System_Description" ItemStyle-Width ="150px">
                                                          <ItemTemplate >
                                                              <asp:Label       ID="lblRoles"     runat="server" Text='<%# Eval("BankToken_Action_Desc") + " " + Eval("BankToken_AccessRight_Desc")%>'      Width="150px"   />
              
                                                          </ItemTemplate>
                                                        </asp:TemplateField> 


                                                  <%--       <asp:TemplateField HeaderText="Action"  SortExpression="Status_Desc" ItemStyle-Width ="100px">
                                                          <ItemTemplate >
                                                              <asp:Label       ID="lblBankTokenAction"     runat="server" Text='<%# Eval("Status_Desc")%>'      Width="100px"   />
              
                                                          </ItemTemplate>
                                                        </asp:TemplateField> 
                     
                                                        <asp:TemplateField HeaderText="Modify" ItemStyle-Width ="60px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" >
                                                          <ItemTemplate >
                          
                                                           <asp:HyperLink ID="btnView" Text="Modify" runat="server" Font-Underline="true" NavigateUrl='<%# "~/RequestItemEntry.aspx?t=ITEM&id=" + Eval("Request_Sys_No") + "&type=O&eid=" + Eval("Emp_ID") %>'></asp:HyperLink>
        
                                                          </ItemTemplate>
                                                        </asp:TemplateField> 
                                            --%>
                                                      </Columns>  
                                                    </UserDefined:CustomGridview>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <br />
                                                                        </td>
                                                                    </tr>
                                                                </ItemTemplate>
                                                            </asp:Repeater>
                                                        </table>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                        <div class="modal-footer">
                                            <div class="mx-auto">
                                                <asp:Button ID="btnBankTokenRoleDetailsContinue"   runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonContinue, "Continue")%>'  class="cssButton"  onclick="btnBankTokenRoleDetailsContinue_Click" />
                                                <asp:Button ID="btnBankTokenRoleDetailsCancel"     runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel")%>'    class="cssButton"  OnClick="btnBankTokenRoleDetailsCancel_Click"/>
                                            </div>
                                        </div>
                                    </div>
                                </asp:Panel>
                            </td>
                        </tr>
                    </table>
                </asp:View>
                <asp:View runat="server" ID="vwEmptyScreen">
                </asp:View>
            </asp:MultiView>
            <br />
            <br />
            <asp:Button runat="server" ID="btnPopupSaveRequestItem" style="display: none" />
            <ajaxtoolkit:ModalPopupExtender    ID="mpeSaveRequestItem"  runat="server" TargetControlID="btnPopupSaveRequestItem" PopupControlID="pnlSaveRequestItem" CancelControlID="btnSaveRequestItemCancel" BackgroundCssClass="cssPopupModalBackground" />
            <asp:Panel ID="pnlSaveRequestItem" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none">
                <div class="modal-content rounded-0" style="height: 100%;">
                    <div class="modal-header">
                        <asp:Label ID="lblSaveRequestItemTitle" runat="server" CssClass="modal-title" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.Confirmation, "Confirmation")%>' />
                        <div class="modal-icon-wrap">
                            <asp:Image runat="server" ID="imgSaveRequestItemIcon" ImageUrl="~/images/icons/iconConfirmation.gif" />
                        </div>
                    </div>
                    <div class="modal-body modal-scroll">
                        <div class="container-fluid" style="padding-left:0;padding-right:0;">
                            <table>
                                <tr>
                                    <td >
                                        <asp:Panel runat="server" ID="pnlNewItemRequest" >
                                            <asp:label ID="lblNewItemRequestTitle" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.NewItemsToRequest, "New Items to Request")%>' CssClass="cssScreenTitle"/>
                                            <br />
                                            <asp:label ID="lblNewItemRequest"  runat="server" Text="" Style="margin-left:15px;"/>
                                        </asp:Panel>
                                    </td>
                                    <td >
                                        <asp:Panel runat="server" ID="pnlNewItemRevoke">
                                            <asp:label ID="lblNewItemRevokeTitle" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ItemsToRevoke, "Items to Revoke")%>'  CssClass="cssScreenTitle"/>
                                            <br />
                                            <asp:label ID="lblNewItemRevoke"  runat="server" Text="" Style="margin-left:15px;"/>
                                        </asp:Panel>
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <div class="mx-auto">
                            <asp:Button ID="btnSaveRequestItemOK"     runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonSubmit, "Submit")%>' class="cssButton"  CommandName="Insert" />
                            <asp:Button ID="btnSaveRequestItemCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel")%>' class="cssButton" />
                        </div>
                    </div>
                </div>
            </asp:Panel>
            <asp:Button runat="server" ID="btnPopupBankTokenSaveRequestItem" style="display: none" />
            <ajaxtoolkit:ModalPopupExtender    ID="mpeBankTokenSaveRequestItem"  runat="server" TargetControlID="btnPopupBankTokenSaveRequestItem" PopupControlID="pnlBankTokenSaveRequestItem"  CancelControlID=""  BackgroundCssClass="cssPopupModalBackground" />
            <asp:Panel ID="pnlBankTokenSaveRequestItem" runat="server" CssClass="cssModalPopup ModalPopup-custom" style="display:none;">
                <div class="modal-content rounded-0">
                    <div class="modal-body p-4 px-5">
                        <div class="main-content text-center">
                            <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close"><span aria-hidden="true"><span class="icon-close2"></span></span></a>
                            <div class="warp-icon mb-4">
                                <asp:Image runat="server" height="36" ID="imgIcon" ImageUrl="~/Images/icons/Warning_Red.png" />
                            </div>
                            <div>
                                <asp:Label runat="server" ID="Label2" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.Confirmation, "Confirmation")%>' CssClass="modal-title" />
                                <asp:Literal runat="server" ID="Literal2" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.SubmitConfirmation, "Do you want to submit this request?")%>'/>
                                <div class="d-flex modal-btn-panel">
                                    <div class="mx-auto">
                                        <asp:Button ID="btnBankTokenSaveRequestItemSubmit" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonSubmit, "Submit")%>' class="cssButton" OnClick="btnSaveRequestItemOK_Click" />
                                        <asp:Button ID="btnBankTokenSaveRequestItemCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel")%>' class="cssButton"  />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>
            <asp:Button runat="server" ID="btnPopupErrorDuplicateItem" style="display: none" />
            <ajaxtoolkit:ModalPopupExtender    ID="mpeErrorDuplicateItem"  runat="server" TargetControlID="btnPopupErrorDuplicateItem" PopupControlID="pnlErrorDuplicateItem" CancelControlID="btnErrorDuplicateItemCancel" BackgroundCssClass="cssPopupModalBackground" />
            <asp:Panel ID="pnlErrorDuplicateItem" runat="server" CssClass="cssModalPopup ModalPopup-custom" style="display:none;">
                <div class="modal-content rounded-0">
                    <div class="modal-body p-4 px-5">
                        <div class="main-content text-center">
                            <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close"><span aria-hidden="true"><span class="icon-close2"></span></span></a>
                            <div class="warp-icon mb-4">
                                <asp:Image runat="server" height="36" ID="Image3" ImageUrl="~/Images/icons/Warning_Red.png" />
                            </div>
                            <div>
                                <asp:Label runat="server" ID="lblError" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption._Error, "Error")%>' CssClass="modal-title" />
                                <asp:Literal runat="server" ID="Literal1" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.DuplicationofRecord, "Duplication of Record - Item is already selected")%>'/>
                                <div class="d-flex modal-btn-panel">
                                    <div class="mx-auto">
                                        <asp:Button ID="btnErrorDuplicateItemCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonOK, "OK")%>' class="cssButton" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>
            <ajaxToolkit:ConfirmButtonExtender ID="btnPopupShowLentItem" runat="server" TargetControlID="btnShowLentItem" DisplayModalPopupID="mpeShowLentItem"/>
            <ajaxtoolkit:ModalPopupExtender    ID="mpeShowLentItem"  runat="server" TargetControlID="btnShowLentItem" PopupControlID="pnlShowLentItem" CancelControlID="btnShowLentItemCancel" BackgroundCssClass="cssPopupModalBackground" />
            <asp:Panel ID="pnlShowLentItem" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none">
                <div class="modal-content rounded-0" style="height: 100%;">
                    <div class="modal-header">
                        <asp:Label runat="server" ID="lblShowLentItemTitle" Text="Information" CssClass="modal-title" style="display:none;" />
                        <asp:label ID="lblLentItemTitle" runat="server" style="float:none;margin:0;text-align:center;" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ListofIssuedItems, "List of Issued Items")%>' CssClass="cssScreenTitle"/>
                    </div>
                    <div class="modal-body modal-scroll">
                        <div class="container-fluid">
                            <table>
                                <tr>
                                    <td valign="top">
                                        <asp:label ID="lblListLentItem"  runat="server" Text=""/>
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <div class="mx-auto">
                            <asp:Button ID="btnShowLentItemCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonOK, "OK")%>' class="cssButtonMid" />
                        </div>
                    </div>
                </div>
            </asp:Panel>
            <asp:Button runat="server" ID="btnPopupShowSystemRequest" style="display: none" />
            <ajaxtoolkit:ModalPopupExtender    ID="mpeShowSystemRequest"  runat="server" TargetControlID="btnPopupShowSystemRequest" PopupControlID="pnlShowSystemRequest"   BackgroundCssClass="cssPopupModalBackground" />
            <asp:Panel ID="pnlShowSystemRequest" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none">
                <div class="modal-content rounded-0">
                    <div class="modal-body p-4 px-5">
                        <div class="main-content text-center">
                            <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close"><span aria-hidden="true"><span class="icon-close2"></span></span></a>
                            <div class="warp-icon mb-4">
                                <asp:Image runat="server" Height="36" ID="imgShowSystemRequest" ImageUrl="~/Images/icons/Warning_Red.png" />
                            </div>
                            <div>
                                <asp:Label runat="server" ID="lblShowSystemRequestTitle" Text="Confirmation" CssClass="modal-title" />
                                <asp:Literal runat="server" ID="litShowSystemRequest" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.ContinueSystemRequestConfirmation, "Do you want to continue with System Request?")%>' />
                                <div class="d-flex modal-btn-panel">
                                    <div class="mx-auto">
                                        <asp:Button ID="btnShowSystemRequestOK" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonYes, "Yes")%>' class="cssButton" OnClick="btnShowSystemRequestOK_Click" />
                                        <asp:Button ID="btnShowSystemRequestNo" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonNo, "No")%>' class="cssButton"  OnClick="btnShowSystemRequestNo_Click" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>
        </insertitemtemplate>
        <%-- edit item template --%>
        <edititemtemplate>
            <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
            <asp:HiddenField ID="txtSaveNew"     runat="server" />
            <asp:HiddenField ID="txtSectionID"   runat="server" Value='<%# Bind("Section_ID") %>' />
            <asp:HiddenField ID="txtRequestSysNo"   runat="server" Value='<%# Bind("Request_SysNo") %>' />
            <asp:HiddenField ID="txtRequestItemStatus"   runat="server" Value='<%# Bind("Request_Status") %>' />
            <asp:HiddenField ID="txtRequestBy"   runat="server" Value='<%# Bind("Request_By") %>' />
            <asp:HiddenField ID="txtOnBehalfBy"   runat="server" Value='<%# Bind("OnBehalf_By")%>' />
            <asp:HiddenField ID="txtItemProvider"   runat="server" Value="ALL" />
            <asp:HiddenField ID="txtRequestCategory"   runat="server" Value='<%# Bind("Request_Category") %>' />
            <div class="col-12" style="margin-bottom: 25px;">
                <div class="title2">
                    <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
                </div>
            </div>
            <%-- buttons --%>
            <asp:Panel runat="server"  ID="pnlButtons" class="buttons" style="margin-bottom: 7px;">
                <div class="btn-group-customize btn-group">
                    <asp:Button ID="btnLockModeRequestItem"   runat="server"  Text="Edit Mode"      class="cssButton"     CommandArgument="View"    OnClick="btnLockModeRequestItem_Click" CausesValidation="false"/>
                    <asp:Button ID="btnSaveAsDraft"   runat="server"  Text="Save as Draft"       class="cssButtonMid" CommandName="Update" OnClick="btnSaveAsDraft_Click" />
                    <asp:Button ID="btnSaveRequestItem"       runat="server"  Text="Submit"  class="cssButton"  OnClick="btnSaveRequestItem_Click" />
                    <asp:Button ID="btnDeleteRequestItem"     runat="server"   Text="Delete"  class="cssButton"  CausesValidation="false" OnClick="btnDeleteRequestItem_Click" />
                    <asp:Button ID="btnShowLentItem"          runat="server"  Text="Show Issued Item" class="cssButtonSemiLong"  CausesValidation="false"  Visible ="false"  />
                    <asp:Button ID="btnSummarySystemRequest"  runat="server"  Text="Summary System Request" class="cssButtonLong"  CausesValidation="false" OnClick="btnSummarySystemRequest_Click"  Style="display: none"   />
                    <asp:Button ID="btnPrintRequestItem"      runat="server"  Text="Print Preview"          class="cssButtonMid"     OnClick="btnPrintOnBoardingForm_Click"  />
                    <asp:Button ID="btnViewApprovalHistory"       runat="server"                      Text="View Request Approval" Class="cssButtonSemiLong"  OnClick="btnViewHistory_Click" CausesValidation="false" />
                    <asp:Button ID="btnAuditRequestItem"      runat="server"                      Text="Audit"            class="cssButton"     OnClick="btnAuditRequestItem_Click"  Style="display: none"/>
                    <asp:Button ID="btnCloseRequestItem"      runat="server" CommandName="Cancel" Text="Close" CausesValidation="False" OnClick="btnCloseRequestItem_Click" class="cssButton" />
                </div>
            </asp:Panel>
            <div class="row">
                <div class="col-12 col-md-4">
                    <asp:label ID="lblEmployeeName" runat="server" Text="Employee Name" CssClass="form-label" />
                    <asp:TextBox ID="txtEmployeeName" runat="server" Text=""  MaxLength="100" class="form-control input cssTextBoxReadOnly" ReadOnly="true"  />
                </div>
                <div class="col-12 col-md-4">
                    <asp:label ID="lblRequestCategory" runat="server" Text="Item Type" CssClass="form-label"  />
                    <asp:DropDownList ID="lstSearchRequestCategory" runat="server" DataSourceID="dtsRequestTypeList" DataTextField="Description" DataValueField="Code"   Width="350px" class="cssDropdownReadOnly" Enabled="false"  OnDataBound="lstSearchRequestCategory_DataBound" OnSelectedIndexChanged="lstSearchRequestCategory_SelectedIndexChanged" AutoPostBack ="true" />
                </div>
            </div>
            <div class="cssBox">
                <div class="row">
                    <div class="col-12 col-md-4" >
                        <asp:label ID="lblRequestRefNo" runat="server" Text="Request Ref. No"  cssclass="form-label" />
                        <asp:TextBox ID="txtRequestRefNo"   runat="server" Text='<%# Bind("Request_RefNo") %>'  class="form-control input cssTextBoxReadOnly"  ReadOnly="true" style="max-width:150px;"/>
                    </div>
                    <div class="col-12 col-md-4">
                        <asp:label ID="lblRequestDate" runat="server" Text="Request Date"  cssclass="form-label" />
                        <asp:TextBox ID="txtRequestDate"   runat="server" Text='<%# Bind("Creation_Date")%>'  class="form-control input cssTextBoxReadOnly"  ReadOnly="true" style="max-width:300px;"/>
                    </div>
                    <div class="col-12 col-md-4" >
                    </div>
                </div>
                <div class="row">
                    <div class="col-12 col-md-4" >
                        <asp:label ID="lblEmployeeID" runat="server" Text="Employee ID"  cssclass="form-label" />
                        <asp:TextBox ID="txtEmployeeID" runat="server"  class="form-control input cssTextBoxReadOnly"  ReadOnly="true" style="max-width:150px;"/>
                    </div>
                    <div class="col-12 col-md-4">
                        <asp:label ID="lblCompany" runat="server" Text="Company"  cssclass="form-label" />
                        <asp:TextBox ID="txtCompanyName" runat="server"  class="form-control input cssTextBoxReadOnly"  ReadOnly="true" style="max-width:300px;"/>
                    </div>
                    <div class="col-12 col-md-4" >
                        <asp:label ID="lblHOD" runat="server" Text="Employee ID"  cssclass="form-label" />
                        <asp:TextBox ID="txtHODName" runat="server"  class="form-control input cssTextBoxReadOnly"  ReadOnly="true" style="max-width:300px;"/>
                    </div>
                </div>
                <div class="row">
                    <div class="col-12 col-md-4">
                        <asp:label ID="lblEmailAccount" runat="server" Text="Email"  cssclass="form-label" />
                        <asp:TextBox ID="txtEmailAccount" runat="server" class="form-control input cssTextBoxReadOnly"  ReadOnly="true" style="max-width:300px;"/>
                    </div>
                    <div class="col-12 col-md-4">
                        <asp:label ID="lblDepartment" runat="server" Text="Department"  cssclass="form-label" />
                        <asp:TextBox ID="txtDepartmentName" runat="server"  class="form-control input cssTextBoxReadOnly"  ReadOnly="true" style="max-width:300px;"/>
                    </div>
                    <div class="col-12 col-md-4">
                        <asp:label ID="lblReportingTo" runat="server" Text="Reporting To"  cssclass="form-label" />
                        <asp:TextBox ID="txtReportingToName" runat="server"  class="form-control input cssTextBoxReadOnly"  ReadOnly="true" style="max-width:250px;"/>
                    </div>
                </div>
            </div>
            <asp:MultiView runat="server" ID="mvNewRequest" ActiveViewIndex="1" OnActiveViewChanged="mvNewRequest_ActiveViewChanged">
                <asp:View runat="server" ID="vwDraftList">
                </asp:View>
                <asp:View runat="server" ID="vwModifyEntryScreen">
                    <ajaxToolkit:TabContainer ID="tcRequestItem" runat="server" CssClass="tab-custom" Width="100%">
        <ajaxToolkit:TabPanel ID="tpIT" runat="server" HeaderText="IT Item Request" Enabled="true" Width="100%">
          <ContentTemplate>


            <div class="row">
               <div class="col-12 col-md-6">
                <UserDefined:CustomGridview id="gvwITLeftEdit" runat="server" 
                  BorderStyle="None"
                  CellPadding="0"  
                  PagerSettings-Position="Top"                   
                  GridLines="None"  
                  AllowPaging="False" 
                  PageSize="10"
                  DataKeyNames="Category_Code" 
                  AllowSorting="true"
                  EmptyDataText=""  
                  ShowHeader="false"                                         
                  AutoGenerateColumns="false"                                                                                 
                  width="95%"
                  OnRowDataBound="Item_RowDataBound" >            
                  <Columns>
                    <asp:TemplateField  >

                      <ItemTemplate >
                          <asp:HiddenField ID="txtItemCategoryCode"  runat="server" Value='<%# Bind("Category_Code") %>' />
                          <asp:HiddenField ID="txtItemFormCode"  runat="server" Value='<%# Bind("ItemForm_Code") %>' />
                          <asp:HiddenField ID="txtItemColumnCode"  runat="server" Value='<%# Bind("ItemColumn_Code") %>' />
                          <asp:HiddenField ID="txtControlTypeCode"  runat="server" Value='<%# Bind("ControlType_Code") %>' />
                          <asp:HiddenField ID="txtItemProviderCode"  runat="server" Value='<%# Bind("ItemProvider_Code") %>' />
                          <asp:Label       ID="lblCategoryDesc"     runat="server" Text='<%# Bind("Category_Desc") %>'  CssClass="cssScreenTitle" />
                          <asp:button ID="btnAddRow" runat="server"  visible="false" Text="Add New" CssClass="cssButton"  CausesValidation="false"/>
                          <br />
                          <asp:Label       ID="lblExternalRemarks"     runat="server" Text='<%# Bind("Category_Remark_External") %>'  />
                          <br />
                          <UserDefined:CustomGridview id="gvwItemDetails" runat="server" 
                              BorderStyle="None"
                              CellPadding="0"  
                              PagerSettings-Position="Top"                   
                              GridLines="None"  
                              AllowPaging="False" 
                              PageSize="10"
                              DataKeyNames="Item_Code" 
                              AllowSorting="true"
                              EmptyDataText=""  
                              ShowHeader="true"                                         
                              AutoGenerateColumns="false"                                                                                 
                              width="100%"
                              OnRowDataBound="ItemDetails_RowDataBound">            
                              <Columns>
                                <asp:TemplateField HeaderText="" visible="false" ItemStyle-Width="40px">
                                  <ItemTemplate >
                                    <asp:HiddenField ID="txtRequestItemAction"  runat="server" Value='<%# Bind("RequestItemAction_Code") %>' />
                                    <asp:CheckBox ID="chkRequest"  runat="server" OnCheckedChanged="chkRequest_CheckedChanged" AutoPostBack="true"  />
                                    <asp:CheckBox ID="chkRevoke"  runat="server"  visible="false"/>
                                  </ItemTemplate>
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText=""  visible="false" >
                                  <ItemTemplate >
                                      <asp:DropDownList ID="lstRequestCompany"  runat="server" class="cssDropdown" Width="150px" AutoPostBack="True" OnDataBound="lstRequestCompany_DataBound"   />
                                      <asp:DropDownList ID="lstRequestBank"  runat="server"  class="cssDropdown" Width="150px" AutoPostBack="True" OnDataBound="lstRequestBank_DataBound"   />
                                  </ItemTemplate>
                                </asp:TemplateField>                                 
                                <asp:TemplateField HeaderText=""  visible="false" ItemStyle-Width="60px">
                                  <ItemTemplate >
                                      
                                    <asp:Label ID="lblRequestAction" runat="server"></asp:Label>
                                  </ItemTemplate>
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="Item"  visible="false" ItemStyle-Width="300px"  HeaderStyle-HorizontalAlign ="Left" >

                                  <ItemTemplate >
                                      <asp:ImageButton ID="btnAttachmentView" runat="server" ImageUrl="~/images/icons/iconAttach.png" />
                                             <asp:HiddenField ID="hdAttachement"  runat="server" Value='<%# Bind("HasItemAttachment") %>' />
                                        <asp:HiddenField ID="hdRemark_External"  runat="server" Value='<%# Bind("Remark_External") %>' />
                                      <asp:HiddenField ID="txtItemCode"  runat="server" Value='<%# Bind("Item_Code") %>' />
                                      <asp:Label       ID="lblItemDesc"  runat="server" Text='<%# Bind("Item_Desc") %>' CssClass="cssLabel"   />
                                  </ItemTemplate>
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="Quantity"  visible="false"  HeaderStyle-HorizontalAlign ="Left" >
                                  <ItemTemplate >
                                       <asp:TextBox      ID="txtQuantity"  runat="server" Width="60px" CssClass="cssTextBox" Text='<%# Bind("Quantity") %>'/>
                                        <asp:RangeValidator ID="rvdQuantity" runat="server" ControlToValidate="txtQuantity" ErrorMessage="Please enter Quantity between 1 and 999" MaximumValue="999" MinimumValue="0.001" Type="Double" Display="none" Enabled="false"/>
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceQuantity" runat="Server" TargetControlID="rvdQuantity" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
           
                                  </ItemTemplate>                                  
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="Remarks" HeaderStyle-HorizontalAlign ="Left"   visible="false">
                                  <ItemTemplate >
                                      <asp:TextBox      ID="txtRemarks"  runat="server" Width="180px" CssClass="cssTextBox" Text='<%# Bind("Remark") %>' MaxLength="8000"  ToolTip='<%# Bind("Remark") %>'/>
                                  </ItemTemplate>                                
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText=""  visible="false">
                                  <ItemTemplate >
                                  
                                      <asp:DropDownList ID="lstRemarks"  runat="server" Width="180px" OnDataBound="lstRemarks_DataBound" />
                                  </ItemTemplate>                                
                                </asp:TemplateField>                                
                              </Columns>  
                            </UserDefined:CustomGridview>
                           <br />
                      </ItemTemplate>
                    </asp:TemplateField> 
                   
                  </Columns>  
                </UserDefined:CustomGridview>
               
              </div>
                <div class="col-12 col-md-6">
                <UserDefined:CustomGridview id="gvwITRightEdit" runat="server" 
                  BorderStyle="None"
                  CellPadding="0"  
                  PagerSettings-Position="Top"                   
                  GridLines="None"  
                  AllowPaging="False" 
                  PageSize="10"
                  DataKeyNames="Category_Code" 
                  AllowSorting="true"
                  EmptyDataText=""  
                  ShowHeader="false"                                         
                  AutoGenerateColumns="false"                                                                                 
                  width="95%"
                  OnRowDataBound="Item_RowDataBound"
                  
                  >            
                  <Columns>
                    <asp:TemplateField  >

                      <ItemTemplate >
                          <asp:HiddenField ID="txtItemCategoryCode"  runat="server" Value='<%# Bind("Category_Code") %>' />
                          <asp:HiddenField ID="txtItemFormCode"  runat="server" Value='<%# Bind("ItemForm_Code") %>' />
                          <asp:HiddenField ID="txtItemColumnCode"  runat="server" Value='<%# Bind("ItemColumn_Code") %>' />
                          <asp:HiddenField ID="txtControlTypeCode"  runat="server" Value='<%# Bind("ControlType_Code") %>' />
                          <asp:HiddenField ID="txtItemProviderCode"  runat="server" Value='<%# Bind("ItemProvider_Code") %>' />
                          <asp:Label       ID="lblCategoryDesc"     runat="server" Text='<%# Bind("Category_Desc") %>'  CssClass="cssScreenTitle" />
                          <asp:button ID="btnAddRow" runat="server"   visible="false" Text="Add New" CssClass="cssButton"  CausesValidation="false"/>
                          <br />
                          <asp:Label       ID="lblExternalRemarks"     runat="server" Text='<%# Bind("Category_Remark_External") %>'  />
                          <br />
                          <UserDefined:CustomGridview id="gvwItemDetails" runat="server" 
                              BorderStyle="None"
                              CellPadding="0"  
                              PagerSettings-Position="Top"                   
                              GridLines="None"  
                              AllowPaging="False" 
                              PageSize="10"
                              DataKeyNames="Item_Code" 
                              AllowSorting="true"
                              EmptyDataText=""  
                              ShowHeader="true"                                         
                              AutoGenerateColumns="false"                                                                                 
                              width="100%"
                              OnRowDataBound="ItemDetails_RowDataBound">            
                              <Columns>
                                <asp:TemplateField HeaderText="" visible="false" ItemStyle-Width="40px">
                                  <ItemTemplate >
                                    <asp:HiddenField ID="txtRequestItemAction"  runat="server" Value='<%# Bind("RequestItemAction_Code") %>' />
                                    <asp:CheckBox ID="chkRequest"  runat="server" OnCheckedChanged="chkRequest_CheckedChanged" AutoPostBack="true"  />
                                    <asp:CheckBox ID="chkRevoke"  runat="server"  visible="false"/>
                                  </ItemTemplate>
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText=""  visible="false" >
                                  <ItemTemplate >
                                      <asp:DropDownList ID="lstRequestCompany"  runat="server" class="cssDropdown" Width="150px" AutoPostBack="True" OnDataBound="lstRequestCompany_DataBound"   />
                                      <asp:DropDownList ID="lstRequestBank"  runat="server"  class="cssDropdown" Width="150px" AutoPostBack="True" OnDataBound="lstRequestBank_DataBound"   />
                                  </ItemTemplate>
                                </asp:TemplateField>                                 
                                <asp:TemplateField HeaderText=""  visible="false" ItemStyle-Width="60px">
                                  <ItemTemplate >
                                      
                                    <asp:Label ID="lblRequestAction" runat="server"></asp:Label>
                                  </ItemTemplate>
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="Item"  visible="false" ItemStyle-Width="300px"  HeaderStyle-HorizontalAlign ="Left" >

                                  <ItemTemplate >
                                      <asp:ImageButton ID="btnAttachmentView" runat="server" ImageUrl="~/images/icons/iconAttach.png" />
                                      <asp:HiddenField ID="txtItemCode"  runat="server" Value='<%# Bind("Item_Code") %>' />
                                      <asp:Label       ID="lblItemDesc"  runat="server" Text='<%# Bind("Item_Desc") %>' CssClass="cssLabel"   />
                              
                                             <asp:HiddenField ID="hdAttachement"  runat="server" Value='<%# Bind("HasItemAttachment") %>' />
                                        <asp:HiddenField ID="hdRemark_External"  runat="server" Value='<%# Bind("Remark_External") %>' />
                                  </ItemTemplate>
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="Quantity"  visible="false"  HeaderStyle-HorizontalAlign ="Left" >
                                  <ItemTemplate >
                                       <asp:TextBox      ID="txtQuantity"  runat="server" Width="60px" CssClass="cssTextBox" Text='<%# Bind("Quantity") %>'/>
                                       <asp:RangeValidator ID="rvdQuantity" runat="server" ControlToValidate="txtQuantity" ErrorMessage="Please enter Quantity between 1 and 999" MaximumValue="999" MinimumValue="0.001" Type="Double" Display="none" Enabled="false"/>
                                       <ajaxToolkit:ValidatorCalloutExtender ID="vceQuantity" runat="Server" TargetControlID="rvdQuantity" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
                                      
                                  </ItemTemplate>                                  
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="Remarks" HeaderStyle-HorizontalAlign ="Left"   visible="false">
                                  <ItemTemplate >
                                      <asp:TextBox      ID="txtRemarks"  runat="server" Width="180px" CssClass="cssTextBox" Text='<%# Bind("Remark") %>' MaxLength="8000"  ToolTip='<%# Bind("Remark") %>'/>
                                  </ItemTemplate>                                
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText=""  visible="false">
                                  <ItemTemplate >
                                  
                                      <asp:DropDownList ID="lstRemarks"  runat="server" Width="180px" OnDataBound="lstRemarks_DataBound" />
                                  </ItemTemplate>                                
                                </asp:TemplateField>                                
                              </Columns>  
                            </UserDefined:CustomGridview>
                           <br />
                      </ItemTemplate>
                    </asp:TemplateField> 
                   
                  </Columns>  
                </UserDefined:CustomGridview>

              </div>             
            </div>
            <div class="row">
                   <div class="col-12">
                        <asp:Label       ID="lblITRemarksEdit"     runat="server" Text="Remarks"  CssClass="form-label" />
                        <asp:TextBox      ID="txtITRemarksEdit"  runat="server" Height="40px" MaxLength="8000"    TextMode="MultiLine" class="form-control input" />
                       </div>
            
            </div>
         

          
             <table width="100%">
                <asp:Panel ID="pnlITProviderReview" runat="server" >
                    <div class="row">
                      <div class="col-12">
                        <asp:Label       ID="lblITProviderComment"     runat="server" Text="Comment by Reviewer"  CssClass="form-label" />
                          <asp:TextBox      ID="txtITProviderComment"  runat="server"  Height="40px" MaxLength="8000" CssClass="form-control input"  TextMode="MultiLine"  />
                      </div>
                    </div>
                    
                    <div class="row" style="display:none">
                      <div class="col-12 col-lg-4">
                          <asp:label ID="lblITReviewedBy" runat="server" Text="Reviewed By"/>
                          <asp:TextBox ID="txtITReviewedBy" runat="server"   MaxLength="60" class="form-control input cssTextBoxReadOnly" ReadOnly="true" />
                      </div>
                       <div class="col-12 col-lg-4">
                          <asp:label ID="lblITReviewedDate" runat="server" Text="Reviewed Date"/>
                          <asp:TextBox ID="txtITReviewedDate" runat="server"    class="form-control input cssTextBoxReadOnly" ReadOnly="true" />
                      </div>
                          <div class="col-12 col-lg-4">
                          <asp:label ID="lblITReviewedStatus" runat="server" Text="Review Status"/>
                          <asp:TextBox ID="txtITReviewedStatus" runat="server"    class="form-control input cssTextBoxReadOnly" ReadOnly="true" />
                      </div>
                      
                    </div>
                    
                    <div class="row">
                     <div class="col-12 button">
                      <div class="btn-group-customize btn-group">
                      
                        <asp:Button ID="btnITProviderReview"   runat="server"  Text="Review Without Comment"      class="cssButtonLong" OnClick="btnITProviderReview_Click" />
                        <asp:Button ID="btnITProviderReviewWComment"   runat="server"  Text="Review With Comment"      class="cssButtonLong" OnClick="btnITProviderReviewWComment_Click" />
                        <asp:Button ID="btnITProviderReject"   runat="server"  Text="Reject"       class="cssButtonMid" OnClick="btnITProviderReject_Click" />
                         
                      </div>
                     </div>
                    </div>
                </asp:Panel> 
          </table>   
        </ContentTemplate>
        </ajaxToolkit:TabPanel>
        <ajaxToolkit:TabPanel ID="tpHR" runat="server" HeaderText="Admin Item Request" Width="100%">
          <ContentTemplate>
          <table>
            <tr>
              <td width="550px" valign="top">
                <UserDefined:CustomGridview id="gvwHRLeftEdit" runat="server" 
                  BorderStyle="None"
                  CellPadding="0"  
                  PagerSettings-Position="Top"                   
                  GridLines="None"  
                  AllowPaging="False" 
                  PageSize="10"
                  DataKeyNames="Category_Code" 
                  AllowSorting="true"
                  EmptyDataText=""  
                  ShowHeader="false"                                         
                  AutoGenerateColumns="false"                                                                                 
                  width="95%"
                  OnRowDataBound="Item_RowDataBound"
                  
                  >            
                  <Columns>
                    <asp:TemplateField  >

                      <ItemTemplate >
                          <asp:HiddenField ID="txtItemCategoryCode"  runat="server" Value='<%# Bind("Category_Code") %>' />
                          <asp:HiddenField ID="txtItemFormCode"  runat="server" Value='<%# Bind("ItemForm_Code") %>' />
                          <asp:HiddenField ID="txtItemColumnCode"  runat="server" Value='<%# Bind("ItemColumn_Code") %>' />
                          <asp:HiddenField ID="txtControlTypeCode"  runat="server" Value='<%# Bind("ControlType_Code") %>' />
                          <asp:HiddenField ID="txtItemProviderCode"  runat="server" Value='<%# Bind("ItemProvider_Code") %>' />
                          <asp:Label       ID="lblCategoryDesc"     runat="server" Text='<%# Bind("Category_Desc") %>'  CssClass="cssScreenTitle" />
                          <asp:button ID="btnAddRow" runat="server" OnClick="btnHRAddRow_Click" visible="false" Text="Add New" CssClass="cssButton"  CausesValidation="false"/>
                          <br />
                          <asp:Label       ID="lblExternalRemarks"     runat="server" Text='<%# Bind("Category_Remark_External") %>'  />
                          <br />
                          <UserDefined:CustomGridview id="gvwItemDetails" runat="server" 
                              BorderStyle="None"
                              CellPadding="0"  
                              PagerSettings-Position="Top"                   
                              GridLines="None"  
                              AllowPaging="False" 
                              PageSize="10"
                              DataKeyNames="Item_Code" 
                              AllowSorting="true"
                              EmptyDataText=""  
                              ShowHeader="true"                                         
                              AutoGenerateColumns="false"                                                                                 
                              width="100%"
                              OnRowDataBound="ItemDetails_RowDataBound">            
                              <Columns>
                                <asp:TemplateField HeaderText="" visible="false" ItemStyle-Width="40px">
                                  <ItemTemplate >
                                    <asp:HiddenField ID="txtRequestItemAction"  runat="server" Value='<%# Bind("RequestItemAction_Code") %>' />
                                    <asp:CheckBox ID="chkRequest"  runat="server" OnCheckedChanged="chkRequest_CheckedChanged" AutoPostBack="true"  />
                                    <asp:CheckBox ID="chkRevoke"  runat="server"  visible="false"/>
                                  </ItemTemplate>
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText=""  visible="false" >
                                  <ItemTemplate >
                                      <asp:DropDownList ID="lstRequestCompany"  runat="server" class="cssDropdown" Width="150px" AutoPostBack="True" OnDataBound="lstRequestCompany_DataBound"   />
                                      <asp:DropDownList ID="lstRequestBank"  runat="server"  class="cssDropdown" Width="150px" AutoPostBack="True" OnDataBound="lstRequestBank_DataBound"   />
                                  </ItemTemplate>
                                </asp:TemplateField>                                 
                                <asp:TemplateField HeaderText=""  visible="false" ItemStyle-Width="60px">
                                  <ItemTemplate >
                                      
                                    <asp:Label ID="lblRequestAction" runat="server"></asp:Label>
                                  </ItemTemplate>
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="Item"  visible="false" ItemStyle-Width="300px"  HeaderStyle-HorizontalAlign ="Left" >

                                  <ItemTemplate >
                                       <asp:ImageButton ID="btnAttachmentView" runat="server" ImageUrl="~/images/icons/iconAttach.png" />
                                             <asp:HiddenField ID="hdAttachement"  runat="server" Value='<%# Bind("HasItemAttachment") %>' />
                                        <asp:HiddenField ID="hdRemark_External"  runat="server" Value='<%# Bind("Remark_External") %>' />
                                      <asp:HiddenField ID="txtItemCode"  runat="server" Value='<%# Bind("Item_Code") %>' />
                                      <asp:Label       ID="lblItemDesc"  runat="server" Text='<%# Bind("Item_Desc") %>' CssClass="cssLabel"   />
                                  </ItemTemplate>
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="Quantity"  visible="false"  HeaderStyle-HorizontalAlign ="Left" >
                                  <ItemTemplate >
                                       <asp:TextBox      ID="txtQuantity"  runat="server" Width="60px" CssClass="cssTextBox" Text='<%# Bind("Quantity") %>'/>
                                       <asp:RangeValidator ID="rvdQuantity" runat="server" ControlToValidate="txtQuantity" ErrorMessage="Please enter Quantity between 1 and 999" MaximumValue="999" MinimumValue="0.001" Type="Double" Display="none" Enabled="false"/>
                                       <ajaxToolkit:ValidatorCalloutExtender ID="vceQuantity" runat="Server" TargetControlID="rvdQuantity" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
                                  </ItemTemplate>                                  
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="Remarks" HeaderStyle-HorizontalAlign ="Left"   visible="false">
                                  <ItemTemplate >
                                      <asp:TextBox      ID="txtRemarks"  runat="server" Width="180px" CssClass="cssTextBox" Text='<%# Bind("Remark") %>' MaxLength="8000"  ToolTip='<%# Bind("Remark") %>'/>
                                  </ItemTemplate>                                
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText=""  visible="false">
                                  <ItemTemplate >
                                  
                                      <asp:DropDownList ID="lstRemarks"  runat="server" Width="180px" OnDataBound="lstRemarks_DataBound" />
                                  </ItemTemplate>                                
                                </asp:TemplateField>                                
                              </Columns>  
                            </UserDefined:CustomGridview>

                       

                             <UserDefined:CustomGridview 
                               id="gvwCustom" 
                               runat="server"
                                        Width="97%"
                                        CellPadding="4"  
                                        PagerSettings-Position="Top"                   
                                        GridLines="Both" 
                                        AllowPaging="False" 
                                        PageSize="10"
                                        AllowSorting="true"
                                        AutoGenerateColumns="false"                                                                                 
                                             CssClass="table table-bordered table-condensed table-hover">         
                              <Columns>
                                <asp:TemplateField HeaderText="Selected">
                                  <ItemTemplate >
                                      <asp:HiddenField ID="txtCustomCode" runat="server" Value='<%# Bind("Item_Code") %>'></asp:HiddenField>
                                      <asp:Label ID="lblCustomDesc" runat="server" Text='<%# Bind("Item_Desc") %>'></asp:Label>
                                  </ItemTemplate>
                                </asp:TemplateField>        
                                <asp:TemplateField HeaderText="" ItemStyle-Width="40px"  >
                                  <ItemTemplate>
                                      <asp:ImageButton ID = "btnDeleteRow"   runat="server"  ImageUrl="~/images/gridview/delete.png"  OnClick="btnDeleteRow_Click" CausesValidation="false" />
                                  </ItemTemplate>
                                </asp:TemplateField>                         
                              </Columns>  
                            </UserDefined:CustomGridview>

                           <%-- <UserDefined:CustomGridview id="gvwCustom" runat="server" 
                              BorderStyle="None"
                              CellPadding="0"  
                              PagerSettings-Position="Top"                   
                              GridLines="None"  
                              AllowPaging="False" 
                              PageSize="10"
                              DataKeyNames="Item_Code" 
                              AllowSorting="true"
                              EmptyDataText=""  
                              ShowHeader="true"                                         
                              AutoGenerateColumns="false"                                                                                 
                              width="100%"
                              >            
                              <Columns>
                                <asp:TemplateField HeaderText=""   >
                                  <ItemTemplate >
                                      <asp:HiddenField ID="txtCustomCode" runat="server" Value='<%# Bind("Item_Code") %>'></asp:HiddenField>
                                      <asp:Label ID="lblCustomDesc" runat="server" Text='<%# Bind("Item_Desc") %>'></asp:Label>
                                  </ItemTemplate>
                                </asp:TemplateField>        
                                <asp:TemplateField HeaderText=""   >
                                  <ItemTemplate>
                                      <asp:ImageButton ID = "btnDeleteRow"   runat="server"  ImageUrl="~/images/gridview/delete.png"  OnClick="btnDeleteRow_Click" CausesValidation="false" />
                                  </ItemTemplate>
                                </asp:TemplateField>                         
                              </Columns>  
                            </UserDefined:CustomGridview>--%>
                            
                             <asp:Panel ID="pnlCabKeyRow" runat="server" Visible="false">

                               
                             <table class="table table-bordered table-condensed table-hover" cellspacing="0" cellpadding="4" rules="all" border="1"  style="width:97%;border-collapse:collapse;">
                                <tbody><tr class="cssGridViewRow">
                                    
                                  <td>
                                    <asp:DropDownList ID="lstRequestSelectName"  runat="server" class="cssDropdown" style="width:100%;" OnDataBound="lstRequestSelectName_DataBound"  OnSelectedIndexChanged="lstRequestSelectName_SelectedIndexChanged" />
                                    <asp:RequiredFieldValidator ID="rfvRequestSelectName" runat="server" ControlToValidate="lstRequestSelectName" ErrorMessage="Please Select Name" Display="none" ValidationGroup="CabinetKeyValidation" />
                                    <ajaxToolkit:ValidatorCalloutExtender ID="vceRequestSelectName" runat="Server" TargetControlID="rfvRequestSelectName" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
                                 </td>
                                    
                                  <td>
                                    <asp:DropDownList ID="lstRequestSelectType"  runat="server"  class="cssDropdown" style="width:100%;" AutoPostBack="True" OnDataBound="lstRequestSelectType_DataBound" OnSelectedIndexChanged="lstRequestSelectType_SelectedIndexChanged"  />
                                    <asp:RequiredFieldValidator ID="rfvRequestSelectType" runat="server" ControlToValidate="lstRequestSelectType" ErrorMessage="Please Select Type" Display="none" ValidationGroup="CabinetKeyValidation" />
                                    <ajaxToolkit:ValidatorCalloutExtender ID="vceRequestSelectType" runat="Server" TargetControlID="rfvRequestSelectType" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
                                 </td> 

                                  <td>
                                    <asp:DropDownList ID="lstRequestSelectLocation"  runat="server" class="cssDropdown" style="width:100%;" AutoPostBack="True" OnDataBound="lstRequestSelectLocation_DataBound"  />
                                    <asp:RequiredFieldValidator ID="rfvRequestSelectLocation" runat="server" ControlToValidate="lstRequestSelectLocation" ErrorMessage="Please Select Location" Display="none" ValidationGroup="CabinetKeyValidation" />
                                    <ajaxToolkit:ValidatorCalloutExtender ID="vceRequestSelectLocation" runat="Server" TargetControlID="rfvRequestSelectLocation" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
                                </td>
                                  <td style="width:60px;">
                                    <asp:ImageButton ID = "btnAddNewRow"   runat="server"  ImageUrl="~/images/gridview/add.png"  OnClick="btnHRAddNewRow_Click" CausesValidation="true" ValidationGroup="CabinetKeyValidation" />
                                    <asp:ImageButton ID = "btnCancelNewRow"   runat="server"  ImageUrl="~/images/gridview/cancel.png"  OnClick="btnHRCancelNewRow_Click" CausesValidation="false" />
                                  </td>
                                  
                                </tr></tbody>
                             </table>
                             </asp:Panel>
                           <br />
                      </ItemTemplate>
                    </asp:TemplateField> 
                   
                  </Columns>  
                </UserDefined:CustomGridview>
               
              </td>
              <td width="550px" valign="top">
                <UserDefined:CustomGridview id="gvwHRRightEdit" runat="server" 
                  BorderStyle="None"
                  CellPadding="0"  
                  PagerSettings-Position="Top"                   
                  GridLines="None"  
                  AllowPaging="False" 
                  PageSize="10"
                  DataKeyNames="Category_Code" 
                  AllowSorting="true"
                  EmptyDataText=""  
                  ShowHeader="false"                                         
                  AutoGenerateColumns="false"                                                                                 
                  width="95%"
                  OnRowDataBound="Item_RowDataBound"
                  
                  >            
                  <Columns>
                    <asp:TemplateField  >

                      <ItemTemplate >
                          <asp:HiddenField ID="txtItemCategoryCode"  runat="server" Value='<%# Bind("Category_Code") %>' />
                          <asp:HiddenField ID="txtItemFormCode"  runat="server" Value='<%# Bind("ItemForm_Code") %>' />
                          <asp:HiddenField ID="txtItemColumnCode"  runat="server" Value='<%# Bind("ItemColumn_Code") %>' />
                          <asp:HiddenField ID="txtControlTypeCode"  runat="server" Value='<%# Bind("ControlType_Code") %>' />
                          <asp:HiddenField ID="txtItemProviderCode"  runat="server" Value='<%# Bind("ItemProvider_Code") %>' />
                          <asp:Label       ID="lblCategoryDesc"     runat="server" Text='<%# Bind("Category_Desc") %>'  CssClass="cssScreenTitle" />
                          <asp:button ID="btnAddRow" runat="server" OnClick="btnHRAddRow_Click" visible="false" Text="Add New" CssClass="cssButton"  CausesValidation="false"/>
                          <br />
                          <asp:Label       ID="lblExternalRemarks"     runat="server" Text='<%# Bind("Category_Remark_External") %>'  />
                          <br />
                          <UserDefined:CustomGridview id="gvwItemDetails" runat="server" 
                              BorderStyle="None"
                              CellPadding="0"  
                              PagerSettings-Position="Top"                   
                              GridLines="None"  
                              AllowPaging="False" 
                              PageSize="10"
                              DataKeyNames="Item_Code" 
                              AllowSorting="true"
                              EmptyDataText=""  
                              ShowHeader="true"                                         
                              AutoGenerateColumns="false"                                                                                 
                              width="100%"
                              OnRowDataBound="ItemDetails_RowDataBound">            
                              <Columns>
                                <asp:TemplateField HeaderText="" visible="false" ItemStyle-Width="40px">
                                  <ItemTemplate >
                                    <asp:HiddenField ID="txtRequestItemAction"  runat="server" Value='<%# Bind("RequestItemAction_Code") %>' />
                                    <asp:CheckBox ID="chkRequest"  runat="server" OnCheckedChanged="chkRequest_CheckedChanged" AutoPostBack="true"  />
                                    <asp:CheckBox ID="chkRevoke"  runat="server"  visible="false"/>
                                  </ItemTemplate>
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText=""  visible="false" >
                                  <ItemTemplate >
                                      <asp:DropDownList ID="lstRequestCompany"  runat="server" class="cssDropdown" Width="150px" AutoPostBack="True" OnDataBound="lstRequestCompany_DataBound"   />
                                      <asp:DropDownList ID="lstRequestBank"  runat="server"  class="cssDropdown" Width="150px" AutoPostBack="True" OnDataBound="lstRequestBank_DataBound"   />
                                  </ItemTemplate>
                                </asp:TemplateField>                                 
                                <asp:TemplateField HeaderText=""  visible="false" ItemStyle-Width="60px">
                                  <ItemTemplate >
                                      
                                    <asp:Label ID="lblRequestAction" runat="server"></asp:Label>
                                  </ItemTemplate>
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="Item"  visible="false" ItemStyle-Width="300px"  HeaderStyle-HorizontalAlign ="Left" >

                                  <ItemTemplate >
                                        <asp:ImageButton ID="btnAttachmentView" runat="server" ImageUrl="~/images/icons/iconAttach.png" />
                                             <asp:HiddenField ID="hdAttachement"  runat="server" Value='<%# Bind("HasItemAttachment") %>' />
                                        <asp:HiddenField ID="hdRemark_External"  runat="server" Value='<%# Bind("Remark_External") %>' />
                                      <asp:HiddenField ID="txtItemCode"  runat="server" Value='<%# Bind("Item_Code") %>' />
                                      <asp:Label       ID="lblItemDesc"  runat="server" Text='<%# Bind("Item_Desc") %>' CssClass="cssLabel"   />
                                  </ItemTemplate>
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="Quantity"  visible="false"  HeaderStyle-HorizontalAlign ="Left" >
                                  <ItemTemplate >
                                       <asp:TextBox      ID="txtQuantity"  runat="server" Width="60px" CssClass="cssTextBox" Text='<%# Bind("Quantity") %>'/>
                                       <asp:RangeValidator ID="rvdQuantity" runat="server" ControlToValidate="txtQuantity" ErrorMessage="Please enter Quantity between 1 and 999" MaximumValue="999" MinimumValue="0.001" Type="Double" Display="none" Enabled="false"/>
                                       <ajaxToolkit:ValidatorCalloutExtender ID="vceQuantity" runat="Server" TargetControlID="rvdQuantity" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
                                  </ItemTemplate>                                  
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="Remarks" HeaderStyle-HorizontalAlign ="Left"   visible="false">
                                  <ItemTemplate >
                                      <asp:TextBox      ID="txtRemarks"  runat="server" Width="180px" CssClass="cssTextBox" Text='<%# Bind("Remark") %>' MaxLength="8000"  ToolTip='<%# Bind("Remark") %>'/>
                                  </ItemTemplate>                                
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText=""  visible="false">
                                  <ItemTemplate >
                                  
                                      <asp:DropDownList ID="lstRemarks"  runat="server" Width="180px" OnDataBound="lstRemarks_DataBound" />
                                  </ItemTemplate>                                
                                </asp:TemplateField>                                
                              </Columns>  
                            </UserDefined:CustomGridview>
                           
                         <UserDefined:CustomGridview 
                               id="gvwCustom" 
                               runat="server"
                                        Width="97%"
                                        CellPadding="4"  
                                        PagerSettings-Position="Top"                   
                                        GridLines="Both" 
                                        AllowPaging="False" 
                                        PageSize="10"
                                        AllowSorting="true"
                                        AutoGenerateColumns="false"                                                                                 
                                             CssClass="table table-bordered table-condensed table-hover">         
                              <Columns>
                                <asp:TemplateField HeaderText="Selected">
                                  <ItemTemplate >
                                      <asp:HiddenField ID="txtCustomCode" runat="server" Value='<%# Bind("Item_Code") %>'></asp:HiddenField>
                                      <asp:Label ID="lblCustomDesc" runat="server" Text='<%# Bind("Item_Desc") %>'></asp:Label>
                                  </ItemTemplate>
                                </asp:TemplateField>        
                                <asp:TemplateField HeaderText="" ItemStyle-Width="40px"  >
                                  <ItemTemplate>
                                      <asp:ImageButton ID = "btnDeleteRow"   runat="server"  ImageUrl="~/images/gridview/delete.png"  OnClick="btnDeleteRow_Click" CausesValidation="false" />
                                  </ItemTemplate>
                                </asp:TemplateField>                         
                              </Columns>  
                            </UserDefined:CustomGridview>
                           
                          <%-- <UserDefined:CustomGridview id="gvwCustom" runat="server" 
                              BorderStyle="None"
                              CellPadding="0"  
                              PagerSettings-Position="Top"                   
                              GridLines="None"  
                              AllowPaging="False" 
                              PageSize="10"
                              DataKeyNames="Item_Code" 
                              AllowSorting="true"
                              EmptyDataText=""  
                              ShowHeader="true"                                         
                              AutoGenerateColumns="false"                                                                                 
                              width="100%"
                              >            
                              <Columns>
                                <asp:TemplateField HeaderText=""   >
                                  <ItemTemplate >
                                      <asp:HiddenField ID="txtCustomCode" runat="server" Value='<%# Bind("Item_Code") %>'></asp:HiddenField>
                                      <asp:Label ID="lblCustomDesc" runat="server" Text='<%# Bind("Item_Desc") %>'></asp:Label>
                                  </ItemTemplate>
                                </asp:TemplateField>        
                                <asp:TemplateField HeaderText=""   >
                                  <ItemTemplate>
                                      <asp:ImageButton ID = "btnDeleteRow"   runat="server"  ImageUrl="~/images/gridview/delete.png"  OnClick="btnDeleteRow_Click" CausesValidation="false" />
                                  </ItemTemplate>
                                </asp:TemplateField>                         
                              </Columns>  
                            </UserDefined:CustomGridview>--%>
                            
                             <asp:Panel ID="pnlCabKeyRow" runat="server" Visible="false">


                             <table class="table table-bordered table-condensed table-hover" cellspacing="0" cellpadding="4" rules="all" border="1"  style="width:97%;border-collapse:collapse;">
                                <tbody><tr class="cssGridViewRow">

                                    <td>
                                    <asp:DropDownList ID="lstRequestSelectName"  runat="server" class="cssDropdown" style="width:100%;" OnDataBound="lstRequestSelectName_DataBound" OnSelectedIndexChanged="lstRequestSelectName_SelectedIndexChanged"/>
                                    <asp:RequiredFieldValidator ID="rfvRequestSelectName" runat="server" ControlToValidate="lstRequestSelectName" ErrorMessage="Please Select Name" Display="none" ValidationGroup="CabinetKeyValidation" />
                                    <ajaxToolkit:ValidatorCalloutExtender ID="vceRequestSelectName" runat="Server" TargetControlID="rfvRequestSelectName" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
                                 </td>

                                    <td>
                                    <asp:DropDownList ID="lstRequestSelectType"  runat="server"  class="cssDropdown" style="width:100%;" AutoPostBack="True" OnDataBound="lstRequestSelectType_DataBound" OnSelectedIndexChanged="lstRequestSelectType_SelectedIndexChanged"  />
                                    <asp:RequiredFieldValidator ID="rfvRequestSelectType" runat="server" ControlToValidate="lstRequestSelectType" ErrorMessage="Please Select Type" Display="none" ValidationGroup="CabinetKeyValidation" />
                                    <ajaxToolkit:ValidatorCalloutExtender ID="vceRequestSelectType" runat="Server" TargetControlID="rfvRequestSelectType" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
                                 </td>

                                  <td>
                                    <asp:DropDownList ID="lstRequestSelectLocation"  runat="server" class="cssDropdown" style="width:100%;" AutoPostBack="True" OnDataBound="lstRequestSelectLocation_DataBound"    />
                                    <asp:RequiredFieldValidator ID="rfvRequestSelectLocation" runat="server" ControlToValidate="lstRequestSelectLocation" ErrorMessage="Please Select Location" Display="none" ValidationGroup="CabinetKeyValidation" />
                                    <ajaxToolkit:ValidatorCalloutExtender ID="vceRequestSelectLocation" runat="Server" TargetControlID="rfvRequestSelectLocation" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
                                </td>
                                  
                                  
                                  <td style="width:60px;">
                                    <asp:ImageButton ID = "btnAddNewRow"   runat="server"  ImageUrl="~/images/gridview/add.png"  OnClick="btnHRAddNewRow_Click" CausesValidation="true" ValidationGroup="CabinetKeyValidation" />
                                    <asp:ImageButton ID = "btnCancelNewRow"   runat="server"  ImageUrl="~/images/gridview/cancel.png"  OnClick="btnHRCancelNewRow_Click" CausesValidation="false" />
                                  </td>
                                  
                                </tr></tbody>
                             </table>
                             </asp:Panel>

                             <asp:Panel ID="pnlSubscriptionRow" runat="server" Visible="false">

                                   <label style="font-weight: bold;">Subscribed Item</label>
                                    <asp:GridView ID="gvwSubscribedEdit" 
                                        runat="server"
                                        Width="97%"
                                        CellPadding="4"  
                                        PagerSettings-Position="Top"                   
                                        GridLines="Both" 
                                        AllowPaging="False" 
                                        PageSize="10"
                                        AllowSorting="true"
                                        EmptyDataText='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.GridNoRecord, "There is no record found")%>'                                        
                                        AutoGenerateColumns="false"                                                                                 
                                             CssClass="table table-bordered table-condensed table-hover"
                    HeaderStyle-CssClass="cssGridViewHeader"
                    RowStyle-CssClass="cssGridViewRow"
                    AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                    PagerStyle-CssClass="cssGridPager"
                    EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">
                                        <Columns>  
                        
                                            <asp:TemplateField HeaderText="" ItemStyle-Width="40px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                              <ItemTemplate >
                                                  <asp:ImageButton ID = "btnRemoveRequestSubscribed"   runat="server"  ImageUrl="~/images/gridview/delete.png"  OnClick="btnRemoveRequestSubscribed_Click"/>
                                              </ItemTemplate>
                                            </asp:TemplateField> 

                                            <asp:TemplateField HeaderText="Category">
                                                <ItemTemplate>
                                                      <asp:Label ID="lblRequestSubscriptionCategory" runat="server" Text='<%# Bind("Subscription_Category_Description") %>'></asp:Label>     
                                                      <asp:HiddenField ID="hdRequestSubscriptionCategory" runat="server" Value='<%# Bind("Subscription_Category_ID") %>'/>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="SubCategory">
                                                <ItemTemplate>
                                                      <asp:Label ID="lblRequestSubscriptionSubCategory" runat="server" Text='<%# Bind("Subscription_Subcategory_Description") %>'></asp:Label>     
                                                      <asp:HiddenField ID="hdRequestSubscriptionSubCategory" runat="server" Value='<%# Bind("Subscription_Subcategory_ID") %>'/>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Name of Magazine/Report">
                                                <ItemTemplate>
                                                       <asp:Label ID="lblRequestSubscriptionSubscription" runat="server" Text='<%# Bind("Subscription_Description") %>'></asp:Label>     
                                                      <asp:HiddenField ID="hdRequestSubscriptionSubscription" runat="server" Value='<%# Bind("Subscription_ID") %>'/>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                        </Columns>
                                   </asp:GridView>

                                   <label style="font-weight: bold;">New Subscription Item</label>

                                   <asp:GridView ID="gvwSubscriptionEdit" 
                                        runat="server"
                                        OnRowDataBound="gvwSubscriptionEdit_RowDataBound"
                                        Width="97%"
                                        CellPadding="4"  
                                        PagerSettings-Position="Top"                   
                                        GridLines="Both" 
                                        AllowPaging="False" 
                                        PageSize="10"
                                        AllowSorting="true"
                                        EmptyDataText='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.GridNoRecord, "There is no record found")%>'                                        
                                        AutoGenerateColumns="false"                                                                                 
                                             CssClass="table table-bordered table-condensed table-hover"
                    HeaderStyle-CssClass="cssGridViewHeader"
                    RowStyle-CssClass="cssGridViewRow"
                    AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                    PagerStyle-CssClass="cssGridPager"
                    EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">
                                        <Columns>  
                        
                                            <asp:TemplateField HeaderText="" ItemStyle-Width="40px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                              <ItemTemplate >
                                                    
                                                  <asp:ImageButton ID = "btnRemoveRequestSubscription"   runat="server"  ImageUrl="~/images/gridview/delete.png"  OnClick="btnRemoveRequestSubscription_Click" RowIndex='<%#Container.DisplayIndex%>'   />
                                              </ItemTemplate>
                                            </asp:TemplateField> 

                                            <asp:TemplateField HeaderText="Category">
                                                <ItemTemplate>
                                                     <asp:Label ID="lblRequestSubscriptionCategory" runat="server" Text='<%# Bind("Subscription_Category_Description") %>'></asp:Label> 
                                                      <asp:DropDownList ID="lstRequestSubscriptionCategory"  runat="server" AutoPostBack="True" OnSelectedIndexChanged="lstRequestSubscriptionCategory_SelectedIndexChanged" class="cssDropdown"/>                                      
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="SubCategory">
                                                <ItemTemplate> 
                                                       <asp:Label ID="lblRequestSubscriptionSubCategory" runat="server" Text='<%# Bind("Subscription_Subcategory_Description") %>'></asp:Label>  
                                                      <asp:DropDownList ID="lstRequestSubscriptionSubCategory"  runat="server"  AutoPostBack="True" OnSelectedIndexChanged="lstRequestSubscriptionSubCategory_SelectedIndexChanged"  class="cssDropdown"/>  
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Name of Magazine/Report">
                                                <ItemTemplate>
                                                      <asp:Label ID="lblRequestSubscriptionSubscription" runat="server" Text='<%# Bind("Subscription_Description") %>'></asp:Label>    
                                                      <asp:DropDownList ID="lstRequestSubscriptionName"  runat="server" class="cssDropdown"/> 
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Action" ItemStyle-Width="50px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                                <ItemTemplate>   
                                                    <asp:Label ID="lblRequestSubscriptionAction" runat="server" Text='<%# Bind("Action") %>'></asp:Label>
                                                    <asp:ImageButton ID = "btnAddRequestSubscription"   runat="server"  ImageUrl="~/images/gridview/add.png"  OnClick="btnAddRequestSubscription_Click"  Visible="false"   />
                                                </ItemTemplate>
                                            </asp:TemplateField> 

                                        </Columns>
                                </asp:GridView>

                             </asp:Panel>

                             <br />
                             
                      </ItemTemplate>
                    </asp:TemplateField> 
                   
                  </Columns>  
                </UserDefined:CustomGridview>

              </td>      

            </tr>
            <tr>
              <td colspan="2">
                <asp:Label       ID="lblHRRemarksEdit"     runat="server" Text="Remarks"  CssClass="cssScreenTitle" />
              </td>
            </tr>
            <tr>
              <td colspan="2">
                <asp:TextBox      ID="txtHRRemarksEdit"  runat="server" Width="1100px" Height="40px" MaxLength="8000"   TextMode="MultiLine"  />
              </td>
            </tr>
          </table> 
          
          <table width="100%">
                <asp:Panel ID="pnlHRProviderReview" runat="server" >
                    <tr>
                      <td colspan="4">
                        <asp:Label       ID="lblHRProviderComment"     runat="server" Text="Comment by Reviewer"  CssClass="cssScreenTitle" />
                      </td>
                    </tr>
                    <tr>
                      <td colspan="4">
                        <asp:TextBox      ID="txtHRProviderComment"  runat="server" Width="1100px" Height="40px" MaxLength="8000"   TextMode="MultiLine" />
                      </td>
                    </tr>
                    <tr style="display:none">
                      <td class="cssLabel"><asp:label ID="lblHRReviewedBy" runat="server" Text="Reviewed By"/></td>
                      <td>
                        <asp:TextBox ID="txtHRReviewedBy" runat="server"  Width="200px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
                      </td>
                      <td class="cssLabel"><asp:label ID="lblHRReviewedDate" runat="server" Text="Reviewed Date" /></td> 
                      <td>
                        <asp:TextBox ID="txtHRReviewedDate" runat="server"   Width="200px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
                      </td> 
                    </tr>
                    <tr style="display:none">
                      <td class="cssLabel"><asp:label ID="lblHRReviewedStatus" runat="server" Text="Review Status"/></td>
                      <td>
                        <asp:TextBox ID="txtHRReviewedStatus" runat="server"  Width="200px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
                      </td>
                      <td></td> 
                      <td></td> 
                    </tr>
                    
                    <tr>
                      <td colspan="4">
                        <div style="text-align:right; width:1100px">
                        <br>
                        <asp:Button ID="btnHRProviderReview"   runat="server"  Text="Review Without Comment"      class="cssButtonLong" OnClick="btnHRProviderReview_Click" />
                        <asp:Button ID="btnHRProviderReviewWComment"   runat="server"  Text="Review With Comment"      class="cssButtonLong" OnClick="btnHRProviderReviewWComment_Click" />
                        <asp:Button ID="btnHRProviderReject"   runat="server"  Text="Reject"       class="cssButtonMid" OnClick="btnHRProviderReject_Click" />
                         
                      </div>
                      </td>
                    </tr>
                </asp:Panel> 
          </table>   
           
        </ContentTemplate>
        </ajaxToolkit:TabPanel>
        <ajaxToolkit:TabPanel ID="tpCS" runat="server" HeaderText="Corp Secretary Item Request" Width="100%">
          <ContentTemplate>
          <table>
            <tr>
              <td width="550px" valign="top">
                <UserDefined:CustomGridview id="gvwCSLeftEdit" runat="server" 
                  BorderStyle="None"
                  CellPadding="0"  
                  PagerSettings-Position="Top"                   
                  GridLines="None"  
                  AllowPaging="False" 
                  PageSize="10"
                  DataKeyNames="Category_Code" 
                  AllowSorting="true"
                  EmptyDataText=""  
                  ShowHeader="false"                                         
                  AutoGenerateColumns="false"                                                                                 
                  width="95%"
                  OnRowDataBound="Item_RowDataBound"
                  
                  >            
                  <Columns>
                    <asp:TemplateField  >

                      <ItemTemplate >
                          <asp:HiddenField ID="txtItemCategoryCode"  runat="server" Value='<%# Bind("Category_Code") %>' />
                          <asp:HiddenField ID="txtItemFormCode"  runat="server" Value='<%# Bind("ItemForm_Code") %>' />
                          <asp:HiddenField ID="txtItemColumnCode"  runat="server" Value='<%# Bind("ItemColumn_Code") %>' />
                          <asp:HiddenField ID="txtControlTypeCode"  runat="server" Value='<%# Bind("ControlType_Code") %>' />
                          <asp:HiddenField ID="txtItemProviderCode"  runat="server" Value='<%# Bind("ItemProvider_Code") %>' />
                          <asp:Label       ID="lblCategoryDesc"     runat="server" Text='<%# Bind("Category_Desc") %>'  CssClass="cssScreenTitle" />
                          <asp:button ID="btnAddRow" runat="server" OnClick="btnAddRow_Click" visible="false" Text="Add New" CssClass="cssButton"  CausesValidation="false"/>
                          <br />
                          <asp:Label       ID="lblExternalRemarks"     runat="server" Text='<%# Bind("Category_Remark_External") %>'  />
                          <br />
                          <UserDefined:CustomGridview id="gvwItemDetails" runat="server" 
                              BorderStyle="None"
                              CellPadding="0"  
                              PagerSettings-Position="Top"                   
                              GridLines="None"  
                              AllowPaging="False" 
                              PageSize="10"
                              DataKeyNames="Item_Code" 
                              AllowSorting="true"
                              EmptyDataText=""  
                              ShowHeader="true"                                         
                              AutoGenerateColumns="false"                                                                                 
                              width="100%"
                              OnRowDataBound="ItemDetails_RowDataBound">            
                              <Columns>
                                <asp:TemplateField HeaderText="" visible="false" ItemStyle-Width="40px">
                                  <ItemTemplate >
                                    <asp:HiddenField ID="txtRequestItemAction"  runat="server" Value='<%# Bind("RequestItemAction_Code") %>' />
                                    <asp:CheckBox ID="chkRequest"  runat="server" OnCheckedChanged="chkRequest_CheckedChanged" AutoPostBack="true"  />
                                    <asp:CheckBox ID="chkRevoke"  runat="server"  visible="false"/>
                                  </ItemTemplate>
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText=""  visible="false" >
                                  <ItemTemplate >
                                      <asp:DropDownList ID="lstRequestCompany"  runat="server" class="cssDropdown" Width="150px" AutoPostBack="True" OnDataBound="lstRequestCompany_DataBound"   />
                                      <asp:DropDownList ID="lstRequestBank"  runat="server"  class="cssDropdown" Width="150px" AutoPostBack="True" OnDataBound="lstRequestBank_DataBound"   />
                                  </ItemTemplate>
                                </asp:TemplateField>                                 
                                <asp:TemplateField HeaderText=""  visible="false" ItemStyle-Width="60px">
                                  <ItemTemplate >
                                      
                                    <asp:Label ID="lblRequestAction" runat="server"></asp:Label>
                                  </ItemTemplate>
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="Item"  visible="false" ItemStyle-Width="300px"  HeaderStyle-HorizontalAlign ="Left" >

                                  <ItemTemplate >
                                        <asp:ImageButton ID="btnAttachmentView" runat="server" ImageUrl="~/images/icons/iconAttach.png" />
                                             <asp:HiddenField ID="hdAttachement"  runat="server" Value='<%# Bind("HasItemAttachment") %>' />
                                        <asp:HiddenField ID="hdRemark_External"  runat="server" Value='<%# Bind("Remark_External") %>' />
                                      <asp:HiddenField ID="txtItemCode"  runat="server" Value='<%# Bind("Item_Code") %>' />
                                      <asp:Label       ID="lblItemDesc"  runat="server" Text='<%# Bind("Item_Desc") %>' CssClass="cssLabel"   />
                                  </ItemTemplate>
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="Quantity"  visible="false"  HeaderStyle-HorizontalAlign ="Left" >
                                  <ItemTemplate >
                                       <asp:TextBox      ID="txtQuantity"  runat="server" Width="60px" CssClass="cssTextBox" Text='<%# Bind("Quantity") %>'/>
                                       <asp:RangeValidator ID="rvdQuantity" runat="server" ControlToValidate="txtQuantity" ErrorMessage="Please enter Quantity between 1 and 999" MaximumValue="999" MinimumValue="0.001" Type="Double" Display="none" Enabled="false"/>
                                       <ajaxToolkit:ValidatorCalloutExtender ID="vceQuantity" runat="Server" TargetControlID="rvdQuantity" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
                                  </ItemTemplate>                                  
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="Remarks" HeaderStyle-HorizontalAlign ="Left"   visible="false">
                                  <ItemTemplate >
                                      <asp:TextBox      ID="txtRemarks"  runat="server" Width="180px" CssClass="cssTextBox" Text='<%# Bind("Remark") %>' MaxLength="8000" ToolTip='<%# Bind("Remark") %>'/>
                                  </ItemTemplate>                                
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText=""  visible="false">
                                  <ItemTemplate >
                                  
                                      <asp:DropDownList ID="lstRemarks"  runat="server" Width="180px" OnDataBound="lstRemarks_DataBound" />
                                  </ItemTemplate>                                
                                </asp:TemplateField>                                
                              </Columns>  
                            </UserDefined:CustomGridview>
                           <br />
                      </ItemTemplate>
                    </asp:TemplateField> 
                   
                  </Columns>  
                </UserDefined:CustomGridview>
               
              </td>
              <td width="550px" valign="top">
                 <UserDefined:CustomGridview id="gvwCSRightEdit" runat="server" 
                  BorderStyle="None"
                  CellPadding="0"  
                  PagerSettings-Position="Top"                   
                  GridLines="None"  
                  AllowPaging="False" 
                  PageSize="10"
                  DataKeyNames="Category_Code" 
                  AllowSorting="true"
                  EmptyDataText=""  
                  ShowHeader="false"                                         
                  AutoGenerateColumns="false"                                                                                 
                  width="95%"
                  OnRowDataBound="Item_RowDataBound"
                  
                  >            
                  <Columns>
                    <asp:TemplateField  >

                      <ItemTemplate >
                          <asp:HiddenField ID="txtItemCategoryCode"  runat="server" Value='<%# Bind("Category_Code") %>' />
                          <asp:HiddenField ID="txtItemFormCode"  runat="server" Value='<%# Bind("ItemForm_Code") %>' />
                          <asp:HiddenField ID="txtItemColumnCode"  runat="server" Value='<%# Bind("ItemColumn_Code") %>' />
                          <asp:HiddenField ID="txtControlTypeCode"  runat="server" Value='<%# Bind("ControlType_Code") %>' />
                          <asp:HiddenField ID="txtItemProviderCode"  runat="server" Value='<%# Bind("ItemProvider_Code") %>' />
                          <asp:Label       ID="lblCategoryDesc"     runat="server" Text='<%# Bind("Category_Desc") %>'  CssClass="cssScreenTitle" />
                          <asp:button ID="btnAddRow" runat="server" OnClick="btnAddRow_Click" visible="false" Text="Add New" CssClass="cssButton" CausesValidation="false"/>
                          <br />
                          <asp:Label       ID="lblExternalRemarks"     runat="server" Text='<%# Bind("Category_Remark_External") %>'  />
                          <br />
                          <UserDefined:CustomGridview id="gvwItemDetails" runat="server" 
                              BorderStyle="None"
                              CellPadding="0"  
                              PagerSettings-Position="Top"                   
                              GridLines="None"  
                              AllowPaging="False" 
                              PageSize="10"
                              DataKeyNames="Item_Code" 
                              AllowSorting="true"
                              EmptyDataText=""  
                              ShowHeader="true"                                         
                              AutoGenerateColumns="false"                                                                                 
                              width="100%"
                              OnRowDataBound="ItemDetails_RowDataBound">            
                              <Columns>
                                <asp:TemplateField HeaderText="" visible="false" ItemStyle-Width="40px">
                                  <ItemTemplate >
                                    <asp:HiddenField ID="txtRequestItemAction"  runat="server" Value='<%# Bind("RequestItemAction_Code") %>' />
                                    <asp:CheckBox ID="chkRequest"  runat="server" OnCheckedChanged="chkRequest_CheckedChanged" AutoPostBack="true"  />
                                    <asp:CheckBox ID="chkRevoke"  runat="server"  visible="false"/>
                                  </ItemTemplate>
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText=""  visible="false" >
                                  <ItemTemplate >
                                      <asp:DropDownList ID="lstRequestCompany"  runat="server" class="cssDropdown" Width="150px" AutoPostBack="True" OnDataBound="lstRequestCompany_DataBound"   />
                                      <asp:DropDownList ID="lstRequestBank"  runat="server"  class="cssDropdown" Width="150px" AutoPostBack="True" OnDataBound="lstRequestBank_DataBound"   />
                                  </ItemTemplate>
                                </asp:TemplateField>                                 
                                <asp:TemplateField HeaderText=""  visible="false" ItemStyle-Width="60px">
                                  <ItemTemplate >
                                      
                                    <asp:Label ID="lblRequestAction" runat="server"></asp:Label>
                                  </ItemTemplate>
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="Item"  visible="false" ItemStyle-Width="300px"  HeaderStyle-HorizontalAlign ="Left" >

                                  <ItemTemplate >
                                        <asp:ImageButton ID="btnAttachmentView" runat="server" ImageUrl="~/images/icons/iconAttach.png" />
                                             <asp:HiddenField ID="hdAttachement"  runat="server" Value='<%# Bind("HasItemAttachment") %>' />
                                        <asp:HiddenField ID="hdRemark_External"  runat="server" Value='<%# Bind("Remark_External") %>' />
                                      <asp:HiddenField ID="txtItemCode"  runat="server" Value='<%# Bind("Item_Code") %>' />
                                      <asp:Label       ID="lblItemDesc"  runat="server" Text='<%# Bind("Item_Desc") %>' CssClass="cssLabel"   />
                                  </ItemTemplate>
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="Quantity"  visible="false"  HeaderStyle-HorizontalAlign ="Left" >
                                  <ItemTemplate >
                                       <asp:TextBox      ID="txtQuantity"  runat="server" Width="60px" CssClass="cssTextBox" Text='<%# Bind("Quantity") %>'/>
                                       <asp:RangeValidator ID="rvdQuantity" runat="server" ControlToValidate="txtQuantity" ErrorMessage="Please enter Quantity between 1 and 999" MaximumValue="999" MinimumValue="0.001" Type="Double" Display="none" Enabled="false"/>
                                       <ajaxToolkit:ValidatorCalloutExtender ID="vceQuantity" runat="Server" TargetControlID="rvdQuantity" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
                                  </ItemTemplate>                                  
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="Remarks" HeaderStyle-HorizontalAlign ="Left"   visible="false">
                                  <ItemTemplate >
                                      <asp:TextBox      ID="txtRemarks"  runat="server" Width="180px" CssClass="cssTextBox" Text='<%# Bind("Remark") %>' MaxLength="8000"  ToolTip='<%# Bind("Remark") %>'/>
                                  </ItemTemplate>                                
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText=""  visible="false">
                                  <ItemTemplate >
                                  
                                      <asp:DropDownList ID="lstRemarks"  runat="server" Width="180px" OnDataBound="lstRemarks_DataBound" />
                                  </ItemTemplate>                                
                                </asp:TemplateField>                                
                              </Columns>  
                            </UserDefined:CustomGridview>
                         
                         
                          <asp:UpdatePanel ID="udpCustom" runat="server" UpdateMode="Conditional">
                          <ContentTemplate>
                           
                           <UserDefined:CustomGridview id="gvwCustom" runat="server" 
                              BorderStyle="None"
                              CellPadding="0"  
                              PagerSettings-Position="Top"                   
                              GridLines="None"  
                              AllowPaging="False" 
                              PageSize="10"
                              DataKeyNames="Item_Code" 
                              AllowSorting="true"
                              EmptyDataText=""  
                              ShowHeader="true"                                         
                              AutoGenerateColumns="false"                                                                                 
                              width="100%"
                              
                              >            
                              <Columns>
                                <asp:TemplateField HeaderText=""   >
                                  <ItemTemplate >
                                      <asp:HiddenField ID="txtCustomCode" runat="server" Value='<%# Bind("Item_Code") %>'></asp:HiddenField>
                                      <asp:Label ID="lblCustomDesc" runat="server" Text='<%# Bind("Item_Desc") %>'></asp:Label>
                                  </ItemTemplate>
                                </asp:TemplateField>        
                                <asp:TemplateField HeaderText=""   >
                                  <ItemTemplate>
                                      <asp:ImageButton ID = "btnDeleteRow"   runat="server"  ImageUrl="~/images/gridview/delete.png"  OnClick="btnDeleteRow_Click" CausesValidation="false" />
                                  </ItemTemplate>
                                </asp:TemplateField>                         
                              </Columns>  
                            </UserDefined:CustomGridview>
                            <asp:Panel ID="pnlNewRow" runat="server" Visible="false">
                             <table>
                                <tr>
                                  <td>
                                    <asp:DropDownList ID="lstRequestSelectCompany"  runat="server" class="cssDropdown" Width="150px" AutoPostBack="True" OnDataBound="lstRequestSelectCompany_DataBound" OnSelectedIndexChanged="lstRequestSelectCompany_SelectedIndexChanged"   />
                                    <asp:RequiredFieldValidator ID="rfvRequestSelectCompany" runat="server" ControlToValidate="lstRequestSelectCompany" ErrorMessage="Please Select Company" Display="none" ValidationGroup="BankTokenValidation" />
                                    <ajaxToolkit:ValidatorCalloutExtender ID="vceRequestSelectCompany" runat="Server" TargetControlID="rfvRequestSelectCompany" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          

                                  </td>
                                  <td>
                                    <asp:DropDownList ID="lstRequestSelectBank"  runat="server"  class="cssDropdown" Width="150px" AutoPostBack="True" OnDataBound="lstRequestSelectBank_DataBound" OnSelectedIndexChanged="lstRequestSelectBank_SelectedIndexChanged"  />
                                     <asp:RequiredFieldValidator ID="rfvRequestSelectBank" runat="server" ControlToValidate="lstRequestSelectBank" ErrorMessage="Please Select Bank" Display="none" ValidationGroup="BankTokenValidation" />
                                    <ajaxToolkit:ValidatorCalloutExtender ID="vceRequestSelectBank" runat="Server" TargetControlID="rfvRequestSelectBank" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          

                                  </td>
                                  <td>
                                    <asp:DropDownList ID="lstSelectRemarks"  runat="server" class="cssDropdown" Width="180px" OnDataBound="lstSelectRemarks_DataBound" />
                                    <asp:RequiredFieldValidator ID="rfvRequestSelectRemarks" runat="server" ControlToValidate="lstSelectRemarks" ErrorMessage="Please Select Rights" Display="none" ValidationGroup="BankTokenValidation" />
                                    <ajaxToolkit:ValidatorCalloutExtender ID="vceRequestSelectRemarks" runat="Server" TargetControlID="rfvRequestSelectRemarks" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
                                  </td>
                                  <td>
                                    <asp:ImageButton ID = "btnAddNewRow"   runat="server"  ImageUrl="~/images/gridview/add.png"  OnClick="btnAddNewRow_Click"  CausesValidation="true"  ValidationGroup="BankTokenValidation"   />
                                    <asp:ImageButton ID = "btnCancelNewRow"   runat="server"  ImageUrl="~/images/gridview/cancel.png"  OnClick="btnCancelNewRow_Click" CausesValidation="false"  />
                                  </td>
                                  
                                </tr>
                             </table>
                             </asp:Panel>
                              <br />
                            </ContentTemplate>
                            </asp:UpdatePanel> 
                      </ItemTemplate>
                    </asp:TemplateField> 
                   
                  </Columns>  
                </UserDefined:CustomGridview>

              </td>             
            </tr>

            <tr>
              <td colspan="2" >
                <UserDefined:ItemRequestBankToken        id="ctrItemRequestBankTokenEdit"        runat="server" Visible="false"/>  
              </td>
            </tr>



            <tr>
              <td colspan="2">
                <asp:Label       ID="lblCSRemarksEdit"     runat="server" Text="Remarks"  CssClass="cssScreenTitle" />
              </td>
            </tr>
            <tr>
              <td colspan="2">
                <asp:TextBox      ID="txtCSRemarksEdit"  runat="server" Width="1100px" Height="40px" MaxLength="8000"   TextMode="MultiLine"   />
              </td>
            </tr>
          </table>  
          
          
          <table width="100%">
                <asp:Panel ID="pnlCSProviderReview" runat="server" >
                    <tr>
                      <td colspan="4">
                        <asp:Label       ID="lblCSProviderComment"     runat="server" Text="Comment by Reviewer"  CssClass="cssScreenTitle" />
                      </td>
                    </tr>
                    <tr>
                      <td colspan="4">
                        <asp:TextBox      ID="txtCSProviderComment"  runat="server" Width="1100px" Height="40px" MaxLength="8000"  TextMode="MultiLine"  />
                      </td>
                    </tr>
                    <tr style="display:none">
                      <td class="cssLabel"><asp:label ID="lblCSReviewedBy" runat="server" Text="Reviewed By"/></td>
                      <td>
                        <asp:TextBox ID="txtCSReviewedBy" runat="server"  Width="200px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
                      </td>
                      <td class="cssLabel"><asp:label ID="lblCSReviewedDate" runat="server" Text="Reviewed Date" /></td> 
                      <td>
                        <asp:TextBox ID="txtCSReviewedDate" runat="server"   Width="200px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
                      </td> 
                    </tr>
                    <tr style="display:none">
                      <td class="cssLabel"><asp:label ID="lblCSReviewedStatus" runat="server" Text="Review Status"/></td>
                      <td>
                        <asp:TextBox ID="txtCSReviewedStatus" runat="server"  Width="200px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
                      </td>
                      <td></td> 
                      <td></td> 
                    </tr>
                    <tr>
                      <td colspan="4">
                        <div style="text-align:right; width:1100px" >
                        <br>
                        <asp:Button ID="btnCSProviderReview"   runat="server"  Text="Review Without Comment"      class="cssButtonLong" OnClick="btnCSProviderReview_Click" />
                        <asp:Button ID="btnCSProviderReviewWComment"   runat="server"  Text="Review With Comment"      class="cssButtonLong" OnClick="btnCSProviderReviewWComment_Click" />
                        <asp:Button ID="btnCSProviderReject"   runat="server"  Text="Reject"       class="cssButtonMid" OnClick="btnCSProviderReject_Click" />
                         
                      </div>
                      </td>
                    </tr>
                </asp:Panel> 
          </table> 
           
        </ContentTemplate>
        </ajaxToolkit:TabPanel>
                    
    </ajaxToolkit:TabContainer>
                </asp:View>
                <asp:View runat="server" ID="vwModifyBankTokenScreen">
                    <table width="100%">
                        <tr>
                            <td colspan="2" width="100%">
                                <asp:Label       ID="lblExistingBankToken"     runat="server" CssClass="cssScreenTitle" Text="Existing Bank Token"    />
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2"><%--     <asp:UpdatePanel ID="udpExistingBankToken" runat="server" UpdateMode="Always" >
                <ContentTemplate> --%>
                                <UserDefined:CustomGridview id="gvwExistingBankToken" runat="server" 
                           
                                CellPadding="4"  
                                PagerSettings-Position="Top"                   
                                GridLines="Both" 
                                AllowPaging="True" 
                                PageSize="10"
                                DataKeyNames="BankToken_SysNo,BankToken_GroupDetail_SysNo,BankToken_AccessRight_Code" 
                                AllowSorting="true"
                                EmptyDataText='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.GridNoRecord, "There is no record found")%>'
                                AutoGenerateColumns="false"                                                                                 
                                  CssClass="table table-bordered table-condensed table-hover"
                                HeaderStyle-CssClass="cssGridViewHeader"
                                RowStyle-CssClass="cssGridViewRow"
                                AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                                PagerStyle-CssClass="cssGridPager"
                                EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                                OnSorting="gvwExistingBankToken_Sort"
                                OnPageIndexChanging="gvwExistingBankToken_PageIndexChanging"
                                OnPageIndexChanged="gvwExistingBankToken_PageIndexChanged"
                                OnRowDataBound="gvwExistingBankToken_RowDataBound">            
                    <Columns>
                      <asp:TemplateField HeaderText="Bank Token Serial No" SortExpression="BankToken_RefNo" ItemStyle-Width ="120px" >
                        <ItemTemplate >
                            <asp:Label       ID="lblBankTokenSerialNo"  runat="server" Text='<%# Eval("BankToken_RefNo") %>'   Width="120px"   />
                        </ItemTemplate>
                      </asp:TemplateField> 
                      <asp:TemplateField HeaderText="Company"  SortExpression="BankToken_Company_Desc" ItemStyle-Width ="230px">
                        <ItemTemplate >
                            <asp:Label       ID="lblExistingBankTokenCompany"     runat="server" Text='<%# Eval("BankToken_Company_Desc")%>'      Width="230px"   />
              
                        </ItemTemplate>
                      </asp:TemplateField> 
                      <asp:TemplateField HeaderText="Bank" SortExpression="BankToken_Bank_Desc" ItemStyle-Width ="130px">
                        <ItemTemplate >
                            <asp:Label       ID="lblExistingBankTokenBank"     runat="server"  Text='<%# Eval("BankToken_Bank_Desc")%>'      Width="130px"  ToolTip="" />
                            <asp:HiddenField ID="txtExistingBankTokenSysNo"     runat="server"  Value='<%# Eval("BankToken_SysNo")%>'/>
                            <asp:HiddenField ID="txtExistingBankTokenGroupDetailSysNo"     runat="server"  Value='<%# Eval("BankToken_GroupDetail_SysNo")%>'/>
                            <asp:HiddenField ID="txtExistingBankTokenBankCode"     runat="server"  Value='<%# Eval("BankToken_Bank_Code")%>'/>
                            <asp:HiddenField ID="txtExistingBankTokenLocationCode"     runat="server"  Value='<%# Eval("BankToken_BankLocation_Code")%>'/>
                            <asp:HiddenField ID="txtExistingBankTokenCompanyCode"     runat="server"  Value='<%# Eval("BankToken_Company_Code")%>'/>
                            <asp:HiddenField ID="txtExistingBankTokenAccessRightCode"     runat="server"  Value='<%# Eval("BankToken_AccessRight_Code")%>'/>
                                                        <asp:HiddenField ID="txtBankToken_Request_Type"     runat="server"  Value='<%# Eval("BankToken_Request_Type")%>'/>
                            <asp:HiddenField ID="txtExistingBankTokenActionCode"     runat="server"  Value='<%# Eval("BankToken_Action_Code")%>'/>
                            <asp:HiddenField ID="txtExistingBankTokenCompanyGroupCode"     runat="server"  Value='<%# Eval("BankToken_CompanyGroup_Code")%>'/>
                        </ItemTemplate>
                      </asp:TemplateField> 
                      <asp:TemplateField HeaderText="Bank Location" SortExpression="BankToken_BankLocation_Desc" ItemStyle-Width ="80px" >
                        <ItemTemplate >
                            <asp:Label       ID="lblExistingBankTokenLocation"  runat="server" Text='<%# Eval("BankToken_BankLocation_Desc") %>'   Width="80px"   />
                        </ItemTemplate>
                      </asp:TemplateField> 
                     
                      <asp:TemplateField HeaderText="Current Access"  SortExpression="BankToken_AccessRight_Desc" ItemStyle-Width ="100px">
                        <ItemTemplate >
                            <asp:Label       ID="lblExistingBankTokenAcccessRight"     runat="server" Text='<%# Eval("BankToken_AccessRight_Desc")%>'      Width="100px"   />
              
                        </ItemTemplate>
                      </asp:TemplateField> 
                              <asp:TemplateField HeaderText="Bank Token Type"  ItemStyle-Width ="100px">
                        <ItemTemplate >
                                <asp:Label       ID="lblBankToken_Request_Type"     runat="server" Text='<%# Eval("BankToken_Request_Type")%>'      Width="100px"   />
              
                        </ItemTemplate>
                      </asp:TemplateField> 
             
                      
                      <asp:TemplateField HeaderText="Action" ItemStyle-Width ="80px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" >
                        <ItemTemplate >
                          <asp:Button ID="btnRemoveExistingBankToken" Text ="Remove" runat="server" CssClass="cssButton" OnClick="btnRemoveExistingBankToken_Click" ></asp:Button>
                         
                        </ItemTemplate>
                      </asp:TemplateField> 
          
                    </Columns>  
                  </UserDefined:CustomGridview>
                                <%--   </ContentTemplate>
            
            </asp:UpdatePanel>  --%></td>
                        </tr>
                        <br />
                        <br />
                        <tr>
                            <td>
                                <asp:Label       ID="lblBankTokenRequestDetails"     runat="server" CssClass="cssScreenTitle" Text="Bank Token Request Details"    />
                            </td>
                            <td align="right">
                                <asp:Button runat="server" ID="btnSelectBankToken" CssClass="cssButtonSemiLong" OnClick="btnSelectBankToken_Click" Text="Select Bank Token" />
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <asp:UpdatePanel runat="server" ID="udpBankTokenRequestDetail" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <UserDefined:CustomGridview id="gvwBankTokenRequestDetailEdit" runat="server" 
                                CellPadding="4"  
                                PagerSettings-Position="Top"                   
                                GridLines="Both" 
                                AllowPaging="False" 
                                PageSize="10"
                                DataKeyNames="BankToken_GroupDetail_SysNo" 
                                AllowSorting="true"
                                EmptyDataText='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.GridNoRecord, "There is no record found")%>'
                                AutoGenerateColumns="false"                                                                                 
                                CssClass="table table-bordered table-condensed table-hover"
                                HeaderStyle-CssClass="cssGridViewHeader"
                                RowStyle-CssClass="cssGridViewRow"
                                AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                                PagerStyle-CssClass="cssGridPager"
                                EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                                OnDataBound="gvwBankTokenRequestDetail_DataBound"
                                OnRowDataBound="gvwBankTokenRequestDetail_RowDataBound"
                                >            
                    <Columns>
                     <asp:TemplateField HeaderText="" ItemStyle-Width="60px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                      <ItemTemplate >
                          <asp:ImageButton ID = "btnRemoveBankTokenRequestDetail"   runat="server"  ImageUrl="~/images/gridview/delete.png"  OnClick="btnRemoveBankTokenRequestDetail_Click"   />
                      </ItemTemplate>
                    </asp:TemplateField> 
                       <asp:TemplateField HeaderText="Company"  SortExpression="" ItemStyle-Width ="250px">
                        <ItemTemplate >
                            <asp:Label       ID="lblBankTokenCompany"     runat="server" Text='<%# Eval("BankToken_Company_Desc")%>'      Width="250px"   />
                           <asp:HiddenField       ID="txtBankTokenCompanyCode"     runat="server"  Value='<%# Eval("BankToken_Company_Code")%>'     />
              
                        </ItemTemplate>
                      </asp:TemplateField> 
                      <asp:TemplateField HeaderText="Bank" SortExpression="" ItemStyle-Width ="130px">
                        <ItemTemplate >
                            <asp:Label       ID="lblBankTokenBank"     runat="server"  Text='<%# Eval("BankToken_Bank_Desc")%>'      Width="130px"  ToolTip="" />
                           <asp:HiddenField       ID="txtBankTokenBankCode"     runat="server"  Value='<%# Eval("BankToken_Bank_Code")%>'     />
                          <asp:HiddenField       ID="txtBankTokenGroupDetailSysNo"     runat="server"  Value='<%# Eval("BankToken_GroupDetail_SysNo")%>'     />
                        </ItemTemplate>
                      </asp:TemplateField> 
                      <asp:TemplateField HeaderText="Bank Location" SortExpression="" ItemStyle-Width ="150px" >
                        <ItemTemplate >
                            <asp:Label       ID="lblBankTokenLocation"  runat="server" Text='<%# Eval("BankToken_BankLocation_Desc") %>'   Width="150px"   />
                           <asp:HiddenField       ID="txtBankTokenLocationCode"     runat="server"  Value='<%# Eval("BankToken_BankLocation_Code")%>'     />
                        </ItemTemplate>
                      </asp:TemplateField> 
                     

                      <asp:TemplateField HeaderText="Action"  SortExpression="" ItemStyle-Width ="150px">
                        <ItemTemplate >
                            <asp:Label       ID="lblBankTokenAction"     runat="server" Text='<%# Eval("BankToken_Action_Desc") + " " + Eval("BankToken_AccessRight_Desc")%>'      Width="150px"   />
                            <asp:HiddenField       ID="lblBankTokenActionCode"     runat="server"  Value='<%# Eval("BankToken_AccessRight_Code")%>'     />
                        </ItemTemplate>
                      </asp:TemplateField> 
                    <%--  
                      <asp:TemplateField HeaderText="Modify" ItemStyle-Width ="60px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" >
                        <ItemTemplate >
                          
                         <asp:HyperLink ID="btnView" Text="Modify" runat="server" Font-Underline="true" NavigateUrl='<%# "~/RequestItemEntry.aspx?t=ITEM&id=" + Eval("Request_Sys_No") + "&type=O&eid=" + Eval("Emp_ID") %>'></asp:HyperLink>
        
                        </ItemTemplate>
                      </asp:TemplateField> 
          --%>
                    </Columns>  
                  </UserDefined:CustomGridview>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                                <asp:Button runat="server" ID="btnPopupBankTokenGroupSelection" style="display: none" />
                                <ajaxtoolkit:ModalPopupExtender    ID="mpeBankTokenGroupSelection"  runat="server" TargetControlID="btnPopupBankTokenGroupSelection" PopupControlID="pnlBankTokenGroupSelection" BackgroundCssClass="cssPopupModalBackground" />
                                <asp:Panel ID="pnlBankTokenGroupSelection" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none">
                                    <asp:UpdatePanel runat="server" ID="udpBankTokenGroupDetails" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <div class="modal-content rounded-0" style="height: 100%;">
                                                <div class="modal-header">
                                                    <asp:Image runat="server" ID="imgBankTokenGroupSelectionInformation" ImageUrl="~/images/icons/iconInformation.gif" Style="display:none" />
                                                    <asp:Label runat="server" ID="Label3" Text="Information" CssClass="modal-title" style="display:none;" />
                                                    <asp:Label runat="server" ID="lblBankTokenGroupSelectionTitleEdit" CssClass="cssScreenTitle" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.BankTokenGroupSelection, "Bank Token Group Selection")%>'/>
                                                </div>
                                                <div class="modal-body modal-scroll">
                                                    <div class="container-fluid">
                                                        <asp:Panel ID="pnlBankTokenSearchGroupFilterEdit" runat="server">
                                                            <div class="row">
                                                                <div class="col-12 col-md-6 col-lg-4">
                                                                    <asp:label ID="lblBankTokenGroupIDEdit" runat="server" Text="Group ID" CssClass="cssLabel"/>
                                                                    <asp:DropDownList ID="lstBankTokenGroupIDEdit" runat="server" Enabled="true"  DataSourceID="dtsMasterBankTokenGroup"  DataTextField="Description" DataValueField="Code" Width="204px" class="cssDropdown" OnDataBound="lstBankTokenGroupID_DataBound" OnSelectedIndexChanged="lstBankTokenGroupID_SelectedIndexChanged" AutoPostBack="true" />
                                                                    <asp:Label ID="lblBankTokenGroupIDValueChangedEdit" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                                                                </div>
                                                            </div>
                                                        </asp:Panel>
                                                        <asp:Panel ID="pnlBankTokenSearchCompanyFilterEdit" runat="server" Visible="false">
                                                            <div class="row">
                                                                <div class="col-12 col-md-6 col-lg-4">
                                                                    <asp:label ID="lblBankTokenSearchCompanyEdit" runat="server" Text="Company" CssClass="cssLabel"/>
                                                                    <asp:DropDownList ID="lstBankTokenSearchCompanyEdit" runat="server" Enabled="true"  DataSourceID="dtsMasterBankTokenCompany"  DataTextField="OrgStruct_Description" DataValueField="OrgStruct_Code" Width="400px" class="cssDropdown" OnDataBound="lstBankTokenSearchCompany_DataBound" OnSelectedIndexChanged="lstBankTokenSearchCompany_SelectedIndexChanged" AutoPostBack="true" />
                                                                    <asp:HiddenField ID="txtBankTokenSearchCompanyValueEdit" runat="server" Value ="" />
                                                                    <asp:Label ID="lblBankTokenSearchCompanyValueChangedEdit" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                                                                </div>
                                                            </div>
                                                        </asp:Panel>
                                                        <asp:Panel ID="pnlBankTokenSearchBankFilterEdit" runat="server" Visible="false">
                                                            <div class="row">
                                                                <div class="col-12 col-md-6 col-lg-4">
                                                                    <asp:label ID="lblBankTokenSearchBankEdit" runat="server" Text="Bank" CssClass="cssLabel"/>
                                                                    <asp:DropDownList ID="lstBankTokenSearchBankEdit" runat="server" Enabled="true"  DataSourceID="dtsMasterBankTokenBank"  DataTextField="Description" DataValueField="Code" Width="400px" class="cssDropdown" OnDataBound="lstBankTokenSearchBank_DataBound" OnSelectedIndexChanged="lstBankTokenSearchBank_SelectedIndexChanged" AutoPostBack="true" />
                                                                    <asp:HiddenField ID="txtBankTokenSearchBankValueEdit" runat="server" Value ="" />
                                                                    <asp:Label ID="lblBankTokenSearchBankValueChangedEdit" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                                                                </div>
                                                            </div>
                                                        </asp:Panel>
                                                        <div class="row">
                                                            <div class="col-12">
                                                                <UserDefined:CustomGridview id="gvwBankTokenGroupDetailsEdit" runat="server" 
                                                    Width="100%"
                                                    CellPadding="4"  
                                                    PagerSettings-Position="Top"                   
                                                    GridLines="Both" 
                                                    AllowPaging="False" 
                                                    PageSize="10"
                                                    DataKeyNames="BankToken_GroupDetail_SysNo" 
                                                    AllowSorting="true"
                                                    EmptyDataText='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.GridNoRecord, "There is no record found")%>'
                                                    AutoGenerateColumns="false"                                                                                 
                                                    CssClass="table table-bordered table-condensed table-hover"
                                                    HeaderStyle-CssClass="cssGridViewHeader"
                                                    RowStyle-CssClass="cssGridViewRow"
                                                    AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                                                    PagerStyle-CssClass="cssGridPager"
                                                    EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                                                    OnDataBound="gvwBankTokenGroupDetailsEdit_DataBound"
                                                    OnRowDataBound="gvwBankTokenGroupDetails_RowDataBound">            
                                        <Columns>
                                         <asp:TemplateField HeaderText=""   ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Center"  >
                                          <ItemTemplate >
                                              <asp:Label       ID="lblBankTokenCompany"     runat="server" Text='<%# Eval("BankToken_Company_Desc")%>'      />
                                        <asp:HiddenField       ID="txtBankTokenCompanyCode"     runat="server"  Value='<%# Eval("BankToken_Company_Code")%>'     />
                          
                                          </ItemTemplate>
                                        </asp:TemplateField> 
                                          <asp:TemplateField HeaderText="Bank" SortExpression=""  >
                                            <ItemTemplate >
                                                <asp:Label       ID="lblBankTokenBank"     runat="server"  Text='<%# Eval("BankToken_Bank_Desc")%>'         ToolTip="" />
                                                <asp:HiddenField       ID="txtBankTokenBankCode"     runat="server"  Value='<%# Eval("BankToken_Bank_Code")%>'     />
                                               <asp:HiddenField       ID="txtBankTokenGroupDetailSysNo"     runat="server"  Value='<%# Eval("BankToken_GroupDetail_SysNo")%>'     />
                                              <asp:HiddenField       ID="txtBankTokenCompanyGroupCode"     runat="server"  Value='<%# Eval("BankToken_CompanyGroup_Code")%>'     />
                                              <asp:HiddenField       ID="txtBankTokenCompanyGroupName"     runat="server"  Value='<%# Eval("BankToken_CompanyGroup_Desc")%>'     />
                          
                                            </ItemTemplate>
                                          </asp:TemplateField> 
                                          <asp:TemplateField HeaderText="Bank Location" SortExpression=""   >
                                            <ItemTemplate >
                                                <asp:Label       ID="lblBankTokenLocation"  runat="server" Text='<%# Eval("BankToken_BankLocation_Desc")%>'     />
                                               <asp:HiddenField       ID="txtBankTokenLocationCode"     runat="server"  Value='<%# Eval("BankToken_BankLocation_Code")%>'     />
                           
                                            </ItemTemplate>
                                          </asp:TemplateField> 
                     
                                          <asp:TemplateField HeaderText="Company"  SortExpression="System_Description"  Visible="false">
                                            <ItemTemplate >
                            
                                            </ItemTemplate>
                                          </asp:TemplateField> 
                                          <asp:TemplateField HeaderText="Approver"  SortExpression=""  Visible ="false">
                                            <ItemTemplate >
                                                <asp:CheckBox       ID="cbApprover"     runat="server"      OnCheckedChanged ="cbApprover_CheckedChanged" AutoPostBack="true"  />
                                            </ItemTemplate>
                                          </asp:TemplateField> 
                                          <asp:TemplateField HeaderText="Administrator"  SortExpression=""  Visible ="false">
                                            <ItemTemplate >
                                                <asp:CheckBox       ID="cbAdministrator"     runat="server"    OnCheckedChanged ="cbAdministrator_CheckedChanged"  AutoPostBack="true"  />
                                            </ItemTemplate>
                                          </asp:TemplateField> 
                                          <asp:TemplateField HeaderText="Preparer"  SortExpression=""   Visible ="false">
                                            <ItemTemplate >
                                                <asp:CheckBox       ID="cbPreparer"     runat="server"    OnCheckedChanged ="cbPreparer_CheckedChanged"  AutoPostBack="true"   />
                                            </ItemTemplate>
                                          </asp:TemplateField> 
                                          <asp:TemplateField HeaderText="Viewer"  SortExpression=""   Visible ="false">
                                            <ItemTemplate >
                                                <asp:CheckBox       ID="cbViewer"     runat="server"    OnCheckedChanged ="cbViewer_CheckedChanged"  AutoPostBack="true"   />
                                            </ItemTemplate>
                                          </asp:TemplateField> 

              
                                        </Columns>  
                                      </UserDefined:CustomGridview>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="modal-footer">
                                                    <div class="mx-auto">
                                                        <asp:Button ID="btnBankTokenGroupSelectionContinueEdit"   runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonContinue, "Continue")%>'  class="cssButton"  onclick="btnBankTokenGroupSelectionContinue_Click" />
                                                        <asp:Button ID="btnBankTokenGroupSelectionCancelEdit"     runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel")%>'    class="cssButton" OnClick="btnBankTokenGroupSelectionCancel_Click" />
                                                    </div>
                                                </div>
                                            </div>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </asp:Panel>
                                <asp:Button runat="server" ID="btnPopupBankTokenRoleDetails" style="display: none" />
                                <ajaxtoolkit:ModalPopupExtender    ID="mpeBankTokenRoleDetails"  runat="server" TargetControlID="btnPopupBankTokenRoleDetails" PopupControlID="pnlBankTokenRoleDetails"  BackgroundCssClass="cssPopupModalBackground" />
                                <asp:Panel ID="pnlBankTokenRoleDetails" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none">
                                    <div class="modal-content rounded-0" style="height: 100%;">
                                        <div class="modal-header">
                                            <asp:Image runat="server" ID="Image5" ImageUrl="~/images/icons/iconInformation.gif" Style="display:none" />
                                            <asp:Label runat="server" ID="Label4" Text="Information" CssClass="modal-title" style="display:none;" />
                                            <asp:Label runat="server" ID="lblRoleDetailsTitle" CssClass="modal-title" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.RoleDetails, "Role Details")%>'/>
                                        </div>
                                        <div class="modal-body modal-scroll">
                                            <div class="container-fluid">
                                                <asp:UpdatePanel runat="server" ID="udpPopupBankTokenRoleDetails" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <table  style="width:100%; text-align:left">
                                                            <asp:Repeater runat="server" ID="rptRoleDetailsEdit" OnItemDataBound="rptRoleDetails_ItemDataBound">
                                                                <ItemTemplate>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:label ID="lblRoleDetailsGroupIDTitle" runat="server" Text="Group ID" CssClass="cssLabel"/>
                                                                        </td>
                                                                        <td >
                                                                            <asp:label ID="lblRoleDetailsGroupID" runat="server" Text='<%# Eval("BankToken_CompanyGroup_Desc")%>' CssClass="cssLabel"/>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:label ID="lblRoleDetailsBankTitle" runat="server" Text="Bank" CssClass="cssLabel"/>
                                                                        </td>
                                                                        <td >
                                                                            <asp:label ID="lblRoleDetailsBank" runat="server" Text='<%# Eval("BankToken_Bank_Desc")%>' CssClass="cssLabel"/>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:label ID="lblRoleDetailsLocationTitle" runat="server" Text="Bank Location" CssClass="cssLabel"/>
                                                                        </td>
                                                                        <td >
                                                                            <asp:label ID="lblRoleDetailsLocation" runat="server" Text='<%# Eval("BankToken_BankLocation_Desc")%>' CssClass="cssLabel"/>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:label ID="lblRoleDetailsCompanyTitle" runat="server" Text="Company" CssClass="cssLabel"/>
                                                                        </td>
                                                                        <td >
                                                                            <asp:label ID="lblRoleDetailsCompany" runat="server" Text='<%# Eval("BankToken_Company_Desc")%>' CssClass="cssLabel"/>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <UserDefined:CustomGridview id="gvwRoleDetails" runat="server" 
                                                              Width="100%"
                                                              CellPadding="4"  
                                                              PagerSettings-Position="Top"                   
                                                              GridLines="Both" 
                                                              AllowPaging="False" 
                                                              PageSize="10"
                                                              DataKeyNames="Employee_ID" 
                                                              AllowSorting="true"
                                                              EmptyDataText='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.GridNoRecord, "There is no record found")%>'
                                                              AutoGenerateColumns="false"                                                                                 
                                                              CssClass="table table-bordered table-condensed table-hover"
                                                                HeaderStyle-CssClass="cssGridViewHeader"
                                                                RowStyle-CssClass="cssGridViewRow"
                                                                AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                                                                PagerStyle-CssClass="cssGridPager"
                                                                EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                                                              OnRowDataBound="gvwRoleDetails_RowDataBound">            
                                                  <Columns>
                   
                                                    <asp:TemplateField HeaderText="Employee Name" SortExpression="" ItemStyle-Width ="120px">
                                                      <ItemTemplate >
                                                          <asp:Label       ID="lblEmployeeName"     runat="server"  Text='<%# Eval("Employee_Name")%>'      Width="120px"  ToolTip="" />
                           
                                                      </ItemTemplate>
                                                    </asp:TemplateField> 
                                                    <asp:TemplateField HeaderText="Employee ID" SortExpression="" ItemStyle-Width ="80px" >
                                                      <ItemTemplate >
                                                          <asp:Label       ID="lblEmployeeID"  runat="server" Text='<%# Eval("Employee_ID")%>'   Width="80px"   />
                                                      </ItemTemplate>
                                                    </asp:TemplateField> 
                     
                                                    <asp:TemplateField HeaderText="Role"  SortExpression="System_Description" ItemStyle-Width ="150px">
                                                      <ItemTemplate >
                                                          <asp:Label       ID="lblRoles"     runat="server" Text='<%# Eval("BankToken_Action_Desc") + " " + Eval("BankToken_AccessRight_Desc") %>'      Width="150px"   />
              
                                                      </ItemTemplate>
                                                    </asp:TemplateField> 


                                              <%--       <asp:TemplateField HeaderText="Action"  SortExpression="Status_Desc" ItemStyle-Width ="100px">
                                                      <ItemTemplate >
                                                          <asp:Label       ID="lblBankTokenAction"     runat="server" Text='<%# Eval("Status_Desc")%>'      Width="100px"   />
              
                                                      </ItemTemplate>
                                                    </asp:TemplateField> 
                     
                                                    <asp:TemplateField HeaderText="Modify" ItemStyle-Width ="60px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" >
                                                      <ItemTemplate >
                          
                                                       <asp:HyperLink ID="btnView" Text="Modify" runat="server" Font-Underline="true" NavigateUrl='<%# "~/RequestItemEntry.aspx?t=ITEM&id=" + Eval("Request_Sys_No") + "&type=O&eid=" + Eval("Emp_ID") %>'></asp:HyperLink>
        
                                                      </ItemTemplate>
                                                    </asp:TemplateField> 
                                        --%>
                                                  </Columns>  
                                                </UserDefined:CustomGridview>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <br />
                                                                        </td>
                                                                    </tr>
                                                                </ItemTemplate>
                                                            </asp:Repeater>
                                                        </table>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                        <div class="modal-footer">
                                            <div class="mx-auto">
                                                <asp:Button ID="btnBankTokenRoleDetailsContinue"   runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonContinue, "Continue")%>'  class="cssButton"  onclick="btnBankTokenRoleDetailsContinue_Click" />
                                                <asp:Button ID="btnBankTokenRoleDetailsCancel"     runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel")%>'    class="cssButton"  OnClick="btnBankTokenRoleDetailsCancel_Click"/>
                                            </div>
                                        </div>
                                    </div>
                                </asp:Panel>
                            </td>
                        </tr>
                    </table>
                </asp:View>
                <asp:View  runat="server" ID="vwEmptyScreen">
                </asp:View>
            </asp:MultiView>
            <br />
            <br />
            <asp:Panel runat="server" ID="pnlStatus" Visible="true" >
                <br />
                <div style="background-color:white!important;">
                    <UserDefined:RequestStatus runat="server" Id="udcRequestStatus" />
                </div>
            </asp:Panel>
            <table width="100%">
                <tbody style="display:none">
                    <asp:Panel ID="pnlApproval" runat="server" style="display:none" >
                        <tr>
                            <td class="cssLabel" colspan="2">
                                <asp:label ID="lblApprovalInformation" runat="server" Text="Approval Information" Font-Bold="true"/>
                            </td>
                            <td class="cssLabel" colspan="2"></td>
                        </tr>
                        <tr>
                            <td  width="150px">
                                <asp:label ID="lblApprovalRequesterBy" runat="server" Text="Request By"/>
                            </td>
                            <td>
                                <asp:TextBox ID="txtRequesterBy" runat="server" Text='<%# Bind("Requester_ByName") %>' Width="400px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
                            </td>
                            <td class="cssLabel"></td>
                            <td ></td>
                        </tr>
                        <tr>
                            <td class="cssLabel">
                                <asp:label ID="lblRequestStatus" runat="server" Text="Request Status"/>
                            </td>
                            <td>
                                <asp:TextBox ID="txtRequestStatusDesc" runat="server" Text='<%# Bind("Request_Status_Desc")%>' Width="400px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
                            </td>
                            <td class="cssLabel"></td>
                            <td ></td>
                        </tr>
                    </asp:Panel>
                </tbody>
            </table>
            <div style="text-align:right;">
                <!-- Delete user popup confirmation --><%--<ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDeleteRequestItem" DisplayModalPopupID="mpeDeleteRequestItem"/>                   
          <ajaxtoolkit:ModalPopupExtender    ID="mpeDeleteRequestItem"  runat="server" TargetControlID="btnDeleteRequestItem" PopupControlID="pnlDeleteRequestItem" OkControlID="btnDeleteRequestItemOK" CancelControlID="btnDeleteRequestItemCancel" BackgroundCssClass="cssPopupModalBackground" />--%>
                <asp:Button runat="server" ID="btnPopupConfirmDelete" style="display: none" />
                <ajaxtoolkit:ModalPopupExtender    ID="mpeDeleteRequestItem"  runat="server" TargetControlID="btnPopupConfirmDelete" PopupControlID="pnlDeleteRequestItem"  CancelControlID="btnDeleteRequestItemCancel" BackgroundCssClass="cssPopupModalBackground" />
                <asp:Panel ID="pnlDeleteRequestItem" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none">
                    <div class="modal-content rounded-0" style="height: 100%;">
                        <div class="modal-header">
                            <asp:Label ID="lblDeleteRequestItemTitle" runat="server" CssClass="modal-title" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.Confirmation, "Confirmation")%>' />
                            <div class="modal-icon-wrap">
                                <asp:Image runat="server" ID="imgDeleteRequestItemIcon" ImageUrl="~/images/icons/iconConfirmation.gif" />
                            </div>
                        </div>
                        <div class="modal-body modal-scroll">
                            <div class="container-fluid">
                                <table style="width:100%; text-align:left">
                                    <tr>
                                        <td >
                                            <asp:Panel runat="server" ID="pnlDeleteItemRequest" BorderStyle="Solid" BorderWidth="1" ScrollBars="Auto" Height="230px" >
                                                <asp:label ID="lblDeleteItemRequestTitle" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.RequestedItem, "Requested Item")%>' CssClass="cssScreenTitle"/>
                                                <br />
                                                <asp:label ID="lblDeleteItemRequest" width="260px" runat="server" Text=""/>
                                            </asp:Panel>
                                        </td>
                                        <td >
                                            <asp:Panel runat="server" ID="pnlDeleteItemRevoke" BorderStyle="Solid" BorderWidth="1"  ScrollBars="Auto" Height="230px">
                                                <asp:label ID="lblDeleteItemRevokeTitle" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.RequestedItemRevoke, "Requested Item (to revoke)")%>'  CssClass="cssScreenTitle"/>
                                                <br />
                                                <asp:label ID="lblDeleteItemRevoke" width="260px" runat="server" Text=""/>
                                            </asp:Panel>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                        </div>
                        <div class="modal-footer">
                            <div class="mx-auto">
                                <asp:Button ID="btnDeleteRequestItemOK"     runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonSubmit, "Submit")%>' class="cssButton"  OnClick="btnDeleteRequestItemOK_Click" />
                                <asp:Button ID="btnDeleteRequestItemCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel")%>' class="cssButton" />
                            </div>
                        </div>
                    </div>
                </asp:Panel>
                <!-- Delete user popup confirmation --><%--<ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDeleteRequestItem" DisplayModalPopupID="mpeDeleteRequestItem"/>                   
          <ajaxtoolkit:ModalPopupExtender    ID="mpeDeleteRequestItem"  runat="server" TargetControlID="btnDeleteRequestItem" PopupControlID="pnlDeleteRequestItem" OkControlID="btnDeleteRequestItemOK" CancelControlID="btnDeleteRequestItemCancel" BackgroundCssClass="cssPopupModalBackground" />--%>
                <asp:Button runat="server" ID="btnPopupConfirmDeleteBankToken" style="display: none" />
                <ajaxtoolkit:ModalPopupExtender    ID="mpeDeleteRequestBankToken"  runat="server" TargetControlID="btnPopupConfirmDelete" PopupControlID="pnlDeleteRequestBankToken"  CancelControlID="btnDeleteRequestBankTokenCancel" BackgroundCssClass="cssPopupModalBackground" />
                <asp:Panel ID="pnlDeleteRequestBankToken" runat="server" CssClass="cssModalPopup ModalPopup-custom" style="display:none;">
                    <div class="modal-content rounded-0">
                        <div class="modal-body p-4 px-5">
                            <div class="main-content text-center">
                                <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close"><span aria-hidden="true"><span class="icon-close2"></span></span></a>
                                <div class="warp-icon mb-4">
                                    <asp:Image runat="server" height="36" ID="imgDeleteUserIcon" ImageUrl="~/Images/icons/Warning_Red.png" />
                                </div>
                                <div>
                                    <asp:Label runat="server" ID="lblDeleteUserTitle" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.Confirmation, "Confirmation")%>' CssClass="modal-title" />
                                    <asp:Literal runat="server" ID="litDeleteUserConfirmation" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.DeleteBankTokenRequestConfirmation, "Do you want to delete this bank token request?")%>'/>
                                    <div class="d-flex modal-btn-panel">
                                        <div class="mx-auto">
                                            <asp:Button ID="btnDeleteRequestBankTokenOK" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonSubmit, "Submit")%>' class="cssButton" OnClick="btnDeleteRequestItemOK_Click" />
                                            <asp:Button ID="btnDeleteRequestBankTokenCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel")%>' class="cssButton"  />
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
                <%-- Session Expiration: Timer End --%><%-- Session Extension: Timer Start --%>
                <asp:UpdatePanel runat="server" id="udpTimerSessionExtension" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:Timer runat="server" id="tmrSessionExtension" OnTick="tmrSessionExtension_onTick" Enabled="false"/>
                        <UserDefined:ShowPopup ID="popShowSessionExtensionPopup" runat="server"/>
                    </ContentTemplate>
                </asp:UpdatePanel>
                <%-- Session Extension: Timer End --%>
            </div>
            <asp:Button runat="server" ID="btnPopupSaveRequestItem" style="display: none" />
            <ajaxtoolkit:ModalPopupExtender    ID="mpeSaveRequestItem"  runat="server" TargetControlID="btnPopupSaveRequestItem" PopupControlID="pnlSaveRequestItem" CancelControlID="btnSaveRequestItemCancel" BackgroundCssClass="cssPopupModalBackground" />
            <asp:Panel ID="pnlSaveRequestItem" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none">
                <div class="modal-content rounded-0" style="height: 100%;">
                    <div class="modal-header">
                        <asp:Label ID="lblSaveRequestItemTitle" runat="server" CssClass="modal-title" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.Confirmation, "Confirmation")%>' />
                        <div class="modal-icon-wrap">
                            <asp:Image runat="server" ID="imgSaveRequestItemIcon" ImageUrl="~/images/icons/iconConfirmation.gif" />
                        </div>
                    </div>
                    <div class="modal-body modal-scroll">
                        <div class="container-fluid" style="padding-left:0;padding-right:0;">
                            <table>
                                <tr>
                                    <td >
                                        <asp:Panel runat="server" ID="pnlNewItemRequest" >
                                            <asp:label ID="lblNewItemRequestTitle" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.NewItemsToRequest, "New Items to Request")%>' CssClass="cssScreenTitle"/>
                                            <br />
                                            <asp:label ID="lblNewItemRequest"  runat="server" Text="" Style="margin-left:15px;"/>
                                        </asp:Panel>
                                    </td>
                                    <td >
                                        <asp:Panel runat="server" ID="pnlNewItemRevoke">
                                            <asp:label ID="lblNewItemRevokeTitle" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ItemsToRevoke, "Items to Revoke")%>'  CssClass="cssScreenTitle"/>
                                            <br />
                                            <asp:label ID="lblNewItemRevoke"  runat="server" Text="" Style="margin-left:15px;" />
                                        </asp:Panel>
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <div class="mx-auto">
                            <asp:Button ID="btnSaveRequestItemOK"     runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonSubmit, "Submit")%>' class="cssButton"  CommandName="Update" />
                            <asp:Button ID="btnSaveRequestItemCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel")%>' class="cssButton" />
                        </div>
                    </div>
                </div>
            </asp:Panel>
            <asp:Button runat="server" ID="btnPopupBankTokenSaveRequestItem" style="display: none" />
            <ajaxtoolkit:ModalPopupExtender    ID="mpeBankTokenSaveRequestItem"  runat="server" TargetControlID="btnPopupBankTokenSaveRequestItem" PopupControlID="pnlBankTokenSaveRequestItem"  CancelControlID=""  BackgroundCssClass="cssPopupModalBackground" />
            <asp:Panel ID="pnlBankTokenSaveRequestItem" runat="server" CssClass="cssModalPopup ModalPopup-custom" style="display:none;">
                <div class="modal-content rounded-0">
                    <div class="modal-body p-4 px-5">
                        <div class="main-content text-center">
                            <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close"><span aria-hidden="true"><span class="icon-close2"></span></span></a>
                            <div class="warp-icon mb-4">
                                <asp:Image runat="server" height="36" ID="Image4" ImageUrl="~/Images/icons/Warning_Red.png" />
                            </div>
                            <div>
                                <asp:Label runat="server" ID="Label2" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.Confirmation, "Confirmation")%>' CssClass="modal-title" />
                                <asp:Literal runat="server" ID="Literal2" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.SubmitConfirmation, "Do you want to submit this request?")%>'/>
                                <div class="d-flex modal-btn-panel">
                                    <div class="mx-auto">
                                        <asp:Button ID="btnBankTokenSaveRequestItemSubmit" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonSubmit, "Submit")%>' class="cssButton" OnClick="btnSaveRequestItemOK_Click" />
                                        <asp:Button ID="btnBankTokenSaveRequestItemCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel")%>' class="cssButton"  />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>
            <asp:Button runat="server" ID="btnPopupErrorDuplicateItem" style="display: none" />
            <ajaxtoolkit:ModalPopupExtender    ID="mpeErrorDuplicateItem"  runat="server" TargetControlID="btnPopupErrorDuplicateItem" PopupControlID="pnlErrorDuplicateItem" CancelControlID="btnErrorDuplicateItemCancel" BackgroundCssClass="cssPopupModalBackground" />
            <asp:Panel ID="pnlErrorDuplicateItem" runat="server" CssClass="cssModalPopup ModalPopup-custom" style="display:none;">
                <div class="modal-content rounded-0">
                    <div class="modal-body p-4 px-5">
                        <div class="main-content text-center">
                            <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close"><span aria-hidden="true"><span class="icon-close2"></span></span></a>
                            <div class="warp-icon mb-4">
                                <asp:Image runat="server" height="36" ID="Image1" ImageUrl="~/Images/icons/Warning_Red.png" />
                            </div>
                            <div>
                                <asp:Label runat="server" ID="Label1" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.Confirmation, "Confirmation")%>' CssClass="modal-title" />
                                <asp:Literal runat="server" ID="litDuplicationRecord" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.SubmitConfirmation, "Do you want to submit this request?")%>'/>
                                <div class="d-flex modal-btn-panel">
                                    <div class="mx-auto">
                                        <asp:Button ID="btnErrorDuplicateItemCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonOK, "OK")%>' class="cssButton" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>
            <ajaxToolkit:ConfirmButtonExtender ID="btnPopupShowLentItem" runat="server" TargetControlID="btnShowLentItem" DisplayModalPopupID="mpeShowLentItem"/>
            <ajaxtoolkit:ModalPopupExtender    ID="mpeShowLentItem"  runat="server" TargetControlID="btnShowLentItem" PopupControlID="pnlShowLentItem" CancelControlID="btnShowLentItemCancel" BackgroundCssClass="cssPopupModalBackground" />
            <asp:Panel ID="pnlShowLentItem" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none">
                <div class="modal-content rounded-0" style="height: 100%;">
                    <div class="modal-header">
                        <asp:Image runat="server" ID="imgPopupShowLentItem" ImageUrl="~/images/icons/iconInformation.gif" style="display:none;"/>
                        <asp:Label runat="server" ID="lblShowLentItemTitle" Text="Information" CssClass="modal-title" style="display:none;" />
                        <asp:label ID="lblLentItemTitle" runat="server" style="float:none;margin:0;text-align:center;" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ListofIssuedItems, "List of Issued Items")%>' CssClass="cssScreenTitle"/>
                    </div>
                    <div class="modal-body modal-scroll">
                        <div class="container-fluid">
                            <table>
                                <tr>
                                    <td valign="top">
                                        <asp:label ID="lblListLentItem"  runat="server" Text=""/>
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <div class="mx-auto">
                            <asp:Button ID="btnShowLentItemCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonOK, "OK")%>' class="cssButtonMid" />
                        </div>
                    </div>
                </div>
            </asp:Panel>
        </edititemtemplate>
    </UserDefined:CustomFormView>

</asp:Content>



