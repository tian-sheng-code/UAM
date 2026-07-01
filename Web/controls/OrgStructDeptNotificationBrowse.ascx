<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="OrgStructDeptNotificationBrowse.ascx.vb" Inherits="OrgStructDeptNotificationBrowse" %>
  <%-- select Department --%>
  <asp:ObjectDataSource ID="dtsOrgStructDeptNotifications" runat="server" TypeName="OrgStructManager" DataObjectTypeName="OrgStruct" SelectMethod="GetOrgStructDeptNotifications" SortParameterName="rStrSort">
    <SelectParameters>
       <asp:QueryStringParameter Name="rStrCode"               QueryStringField="id"   Type="String" />
       <asp:QueryStringParameter Name="rStrOrgStructName"      Type="String" />
       <asp:QueryStringParameter Name="rStrDepartmentName"     Type="String" />
       <asp:QueryStringParameter Name="rStrStatus"             Type="String" DefaultValue="A"  />
       <asp:Parameter            Name="rObjMessage"            Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>  

        <%-- OrgStruct status --%>
  <asp:ObjectDataSource ID="dtsEmployeeList" runat="server" SelectMethod="GetSupervisorList" TypeName="UserManager"  DataObjectTypeName="User">
  
  </asp:ObjectDataSource>

  <asp:HiddenField runat="server" ID="txtOrgStructCode" />

  <%-- grid --%>
  <asp:UpdatePanel ID="udpOrgStructDeptNotificationBrowse" runat="server" >
  <ContentTemplate> 
        
    <table style="width:100%;">

      <tr>
        <td  class="cssLabel">
          <asp:label ID="lblDepartment" runat="server" Text="Notification Recipient" Width="250px" />
            <asp:HiddenField runat="server" ID="txtDeptNotificationDeleted" />
        </td>
             </tr>
      <tr>
        <td>
       <%-- DataSourceID="dtsOrgStructDeptNotifications" --%>
        <UserDefined:CustomGridview id="gvwOrgStructDeptNotificationBrowse" runat="server" 
                    
                    CellPadding="4"  
                    PagerSettings-Position="Top"                   
                    GridLines="Both" 
                    AllowPaging="False" 
                    PageSize="10"
                    DataKeyNames="Department_Code" 
                    AllowSorting="False"
                    EmptyDataText='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.GridNoRecord, "There is no record found")%>'
                    AutoGenerateColumns="false"                                                                                 
                    CssClass="table table-bordered table-condensed table-hover" 
                    HeaderStyle-CssClass="cssGridViewHeader" 
                    RowStyle-CssClass="cssGridViewRow"
                    AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                    PagerStyle-CssClass="cssGridPager"
                    EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow" >            
          <Columns>
           <asp:TemplateField HeaderText="Employee" SortExpression=""  >
            <ItemTemplate>
               <asp:label ID="lblEmpName" runat="server" Text='<%# Eval("Emp_Name") %>' style="width:100%;" />
               <asp:HiddenField ID="lblEmpID" runat="server" Value='<%# Eval("Emp_ID") %>' />
            </ItemTemplate>
          </asp:TemplateField> 
          <asp:TemplateField HeaderText="Email" SortExpression="" ItemStyle-Width ="250px" >
            <ItemTemplate >
                <asp:Label    ID="lblEmail"     runat="server"  Text='<%# Bind("Emp_Email") %>' style="width:100%;"       />
            </ItemTemplate>
          </asp:TemplateField> 

          <asp:TemplateField HeaderText="" ItemStyle-Width="60px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">

            <ItemTemplate >
                <asp:ImageButton ID = "btnDelete"   runat="server"  ImageUrl="~/images/gridview/delete.png" CommandName="Delete" OnClick="btnDelete_Click" Visible='<%# IsInEditMode %>' />
            </ItemTemplate>
          </asp:TemplateField> 
   
          </Columns>  
          
        </UserDefined:CustomGridview>

         <asp:Panel ID="pnlAddNewDeptNotificationTitle" runat="server" Visible = "false" >
          <table>
            <tr>
              
              <td class="cssLabel" ><asp:label ID="lblDescriptionTitle" runat="server" Text="System" style="display:none;" /></td>
              
            </tr>
          </table>
        </asp:Panel>


        <asp:Panel ID="pnlAddNewDeptNotification" runat="server" Visible = "false"  >
            <table style="width:100%;">
            <tr>
            
              <td >
                <div class="cssLabel"><asp:label ID="lblDeptNotificationNewEmpID" runat="server"  Text="Employee"/></div>
                <asp:HiddenField ID="txtDeptNotificationNewEmpID" runat="server"  ></asp:HiddenField>
                <asp:TextBox ID="txtDeptNotificationNewEmpName" runat="server" style="width:100%;" Visible="false" ></asp:TextBox>
                <asp:DropDownList ID="lstDeptNotificationNew" runat="server" DataSourceID="dtsEmployeeList" DataTextField="User_Name" DataValueField="User_ID"  style="width:100%;" class="cssDropdownMandatory" OnDataBound="lstDeptNotificationNew_DataBound"  OnSelectedIndexChanged="lstDeptNotificationNew_SelectedIndexChanged" AutoPostBack="true" />
                <%-- Status Validation --%>
                <asp:RequiredFieldValidator ID="rfvDeptNotificationNew" runat="server" ControlToValidate="txtDeptNotificationNewEmpName" ErrorMessage="Please enter Name and Email" Display="None"  Enabled = "false" />
                <ajaxToolkit:ValidatorCalloutExtender ID="vceDeptNotificationNew" runat="Server" TargetControlID="rfvDeptNotificationNew"  CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
              </td>
              <td style="width:250px;">
                <div class="cssLabel"><asp:label ID="lblDeptNotificationNewEmail" runat="server"  Text="Email"/></div>
                <asp:TextBox ID="txtDeptNotificationNewEmail" runat="server" style="width:100%;" ReadOnly="true"></asp:TextBox>
              </td>

              <td style="width:30px;">
                <asp:ImageButton ID="btnAddNew" runat="server"  Style="margin-top: 15px;"    ImageUrl="~/images/gridview/add.png" OnClick="btnAddDepartment_Click"  />
                </td>
              <td style="width:30px;">
                <asp:ImageButton ID="btnCancel" runat="server" Style="margin-top: 15px;"     ImageUrl="~/images/gridview/cancel.png" OnClick ="btnCancelDepartment_Click" CausesValidation="false" />
              </td>
            </tr>
          </table>
        </asp:Panel>
        </td>
             </tr>
      <tr>
        <td valign="top">
        <asp:Button ID="btnAddNewDepartment" runat="server" Text="Add New" OnClick="btnAddNewDepartment_Click" class="cssButtonDisabled" Visible="false" CausesValidation="false" />        
        </td>
      </tr>

              <tr>
        <td colspan="3">
          <asp:label ID="lblDeptNotificationRemarks" runat="server" Text="Notification for any department list update. Please leave the list empty if notification is not required."  />
        </td>
      </tr>
    </table>
    
          
  </ContentTemplate>
  </asp:UpdatePanel>              
