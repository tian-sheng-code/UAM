<%@ Control Language="VB" AutoEventWireup="false" CodeFile="OrgStructDeptBrowse.ascx.vb" Inherits="OrgStructDeptBrowse" %>
  <%-- select Department --%>
  <asp:ObjectDataSource ID="dtsOrgStructDepts" runat="server" TypeName="OrgStructManager" DataObjectTypeName="OrgStruct" SelectMethod="GetOrgStructDepts" SortParameterName="rStrSort">
    <SelectParameters>
       <asp:QueryStringParameter Name="rStrCode"               QueryStringField="id"   Type="String" />
       <asp:QueryStringParameter Name="rStrOrgStructName"      Type="String" />
       <asp:QueryStringParameter Name="rStrDepartmentName"     Type="String" />
       <asp:QueryStringParameter Name="rStrStatus"             Type="String" DefaultValue="A"  />
       <asp:QueryStringParameter Name="rStrSystemCode"         Type="String" />
       <asp:Parameter            Name="rObjMessage"            Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>  

        <%-- OrgStruct status --%>
  <asp:ObjectDataSource ID="dtsOrgStructListStatus" runat="server" SelectMethod="GetSYS_OrgStructHeadStatusList" TypeName="OrgStructManager">
  
  </asp:ObjectDataSource>

  <asp:HiddenField runat="server" ID="txtOrgStructCode" />

  <%-- grid --%>
  <asp:UpdatePanel ID="udpOrgStructDeptBrowse" runat="server" >
  <ContentTemplate> 
        
    <table>
      <tr>
        <td  class="cssLabel">
          <asp:label ID="lblDepartment" runat="server" Text="Department" Width="250px" />
            <asp:HiddenField runat="server" ID="txtDeptDeleted" />
        </td>
        <td>
       <%-- DataSourceID="dtsOrgStructDepts" --%>
        <UserDefined:CustomGridview id="gvwOrgStructDeptBrowse" runat="server" 
                    
                    CellPadding="4"  
                    PagerSettings-Position="Top"                   
                    GridLines="Both" 
                    AllowPaging="False" 
                    PageSize="10"
                    DataKeyNames="Department_Code" 
                    AllowSorting="False"
                    EmptyDataText='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.GridNoRecord, "There is no record found")%>'
                    AutoGenerateColumns="false"                                                                                 
                    CssClass="cssGridView" 
                    HeaderStyle-CssClass="cssGridViewHeader" 
                    RowStyle-CssClass="cssGridViewRow"
                    AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                    PagerStyle-CssClass="cssGridPager"
                    EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow" Width="550px">            
          <Columns>
           <asp:TemplateField HeaderText="Code" SortExpression="" ItemStyle-Width ="80px" >
            <EditItemTemplate >
                <asp:label ID="lblCode" runat="server" Text='<%# Eval("Department_Code") %>' Width="80px"/>
            </EditItemTemplate>
            <ItemTemplate >
                 <asp:label ID="lblCode" runat="server" Text='<%# Eval("Department_Code") %>' Width="80px"/>
            </ItemTemplate>
          </asp:TemplateField> 
          <asp:TemplateField HeaderText="Description" SortExpression="" ItemStyle-Width ="320px">
            <EditItemTemplate >
                <asp:TextBox ID="txtDescription"         runat="server"  Text='<%# Bind("Department_Desc") %>'          Width="320px" class="cssTextBoxMandatory" MaxLength ="50" />
                <%-- Description Validation --%>
                <asp:RequiredFieldValidator ID="rfvDescription" runat="server" ControlToValidate="txtDescription" ErrorMessage="Please enter description" Display="None"  Enabled = "false" />
                <ajaxToolkit:ValidatorCalloutExtender ID="vceDescription" runat="Server" TargetControlID="rfvDescription"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
                
            </EditItemTemplate>
            <ItemTemplate >
                <asp:Label    ID="lblDescription"     runat="server"  Text='<%# Bind("Department_Desc") %>'    Visible='<%# Not CBool(IsInEditMode) %>'   Width="320px"    />
                 <asp:TextBox ID="txtDescription"     runat="server"  Text='<%# Bind("Department_Desc") %>'    Visible='<%# IsInEditMode %>'     Width="320px" class="cssTextBoxMandatory" MaxLength ="50" />
                <%-- Description Validation --%>
                <asp:RequiredFieldValidator ID="rfvDescription" runat="server" ControlToValidate="txtDescription" ErrorMessage="Please enter description" Display="None"  Enabled = "false" />
                <ajaxToolkit:ValidatorCalloutExtender ID="vceDescription" runat="Server" TargetControlID="rfvDescription"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
            </ItemTemplate>
          </asp:TemplateField> 
          <asp:TemplateField HeaderText="Status" SortExpression="Status" ItemStyle-Width ="70px">
          <EditItemTemplate >
              <asp:DropDownList ID="lstStatus" runat="server" DataSourceID="dtsOrgStructListStatus" DataTextField="Description" DataValueField="Code" Width="65px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Status") %>'   />
              <%-- Status Validation --%>
              <asp:RequiredFieldValidator ID="rfvStatus" runat="server" ControlToValidate="lstStatus" ErrorMessage="Please Select Status" Display="None"/>
              <ajaxToolkit:ValidatorCalloutExtender ID="vceStatus" runat="Server" TargetControlID="rfvStatus"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </EditItemTemplate>
          <ItemTemplate >
              <asp:Label       ID="lblStatus"     runat="server" Text='<%# Bind("Status_Desc") %>' Width="65px"   Visible='<%# Not CBool(IsInEditMode) %>' />
              <asp:DropDownList ID="lstStatus" runat="server" DataSourceID="dtsOrgStructListStatus" DataTextField="Description" Width="65px" DataValueField="Code"  class="cssDropdownMandatory" SelectedValue='<%# Bind("Status") %>'   Visible='<%# IsInEditMode %>'/>
              <%-- Status Validation --%>
              <asp:RequiredFieldValidator ID="rfvStatus" runat="server" ControlToValidate="lstStatus" ErrorMessage="Please Select Status" Display="None" Enabled='<%# IsInEditMode %>'/>
              <ajaxToolkit:ValidatorCalloutExtender ID="vceStatus" runat="Server" TargetControlID="rfvStatus"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </ItemTemplate>
        </asp:TemplateField> 
          <asp:TemplateField HeaderText="" ItemStyle-Width="60px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
            <HeaderTemplate >
            
            </HeaderTemplate>
            
            <ItemTemplate >
                <asp:ImageButton ID = "btnDelete"   runat="server"  ImageUrl="~/images/gridview/delete.png" CommandName="Delete" OnClick="btnDelete_Click" Visible='<%# IsInEditMode %>' />
            </ItemTemplate>
          </asp:TemplateField> 
   
          </Columns>  
          
        </UserDefined:CustomGridview>
         <asp:Panel ID="pnlAddNewDepartmentTitle" runat="server" Visible = "false" >
          <table>
            <tr>
              <td class="cssLabel" style="width: 85px"><asp:label ID="lblCodeTitle" runat="server" Text="Code"/></td>
              <td class="cssLabel" style="width: 325px"><asp:label ID="lblDescriptionTitle" runat="server" Text="Description"/></td>
              <td class="cssLabel" style="width: 75px"><asp:label ID="lblStatusTitle" runat="server" Text="Status"/></td>
            </tr>
          </table>
        </asp:Panel>
        <asp:Panel ID="pnlAddNewDepartment" runat="server" Visible = "false"  >
          <table>
            <tr>
              <td style="width: 83px">
                <asp:TextBox ID="txtCodeNew"         runat="server"  Text='<%# Bind("Department_Code") %>'          Width="80px" class="cssTextBoxMandatory" MaxLength ="6" />
                <%-- Code Validation --%>
                <asp:RequiredFieldValidator ID="rfvCodeNew" runat="server" ControlToValidate="txtCodeNew" ErrorMessage="Please enter Code" Display="None"  Enabled = "false" />
                <ajaxToolkit:ValidatorCalloutExtender ID="vceCodeNew" runat="Server" TargetControlID="rfvCodeNew"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />

              </td>
              <td style="width: 323px">
                <asp:TextBox ID="txtDescriptionNew"         runat="server"  Text='<%# Bind("Department_Desc") %>'          Width="320px" class="cssTextBoxMandatory" MaxLength ="50" />
                <%-- Description Validation --%>
                <asp:RequiredFieldValidator ID="rfvDescriptionNew" runat="server" ControlToValidate="txtDescriptionNew" ErrorMessage="Please enter description" Display="None"  Enabled = "false" />
                <ajaxToolkit:ValidatorCalloutExtender ID="vceDescriptionNew" runat="Server" TargetControlID="rfvDescriptionNew"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
              </td>
              <td style="width: 73px">
                <asp:DropDownList ID="lstStatusNew" runat="server" DataSourceID="dtsOrgStructListStatus" DataTextField="Description" DataValueField="Code" Width="73px" class="cssDropdownMandatory"    />
                <%-- Status Validation --%>
                <asp:RequiredFieldValidator ID="rfvStatusNew" runat="server" ControlToValidate="lstStatusNew" ErrorMessage="Please Select Status" Display="None"  Enabled = "false" />
                <ajaxToolkit:ValidatorCalloutExtender ID="vceStatusNew" runat="Server" TargetControlID="rfvStatusNew"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
              </td>

              <td>
                <asp:ImageButton ID="btnAddNew" runat="server"    ImageUrl="~/images/gridview/add.png" OnClick="btnAddDepartment_Click"  />
                </td>
                <td>
                <asp:ImageButton ID="btnCancel" runat="server"    ImageUrl="~/images/gridview/cancel.png" OnClick ="btnCancelDepartment_Click" CausesValidation="false" />
              </td>
            </tr>
          </table>
        </asp:Panel>
        </td>
        <td valign="top">
        <asp:Button ID="btnAddNewDepartment" runat="server" Text="Add New" OnClick="btnAddNewDepartment_Click" class="cssButtonDisabled" Visible="false" CausesValidation="false" />        
        </td>
      </tr>
    </table>
    
          
  </ContentTemplate>
  </asp:UpdatePanel>              
