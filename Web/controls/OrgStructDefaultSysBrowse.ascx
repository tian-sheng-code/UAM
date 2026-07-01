<%@ Control Language="VB" AutoEventWireup="false" CodeBehind="OrgStructDefaultSysBrowse.ascx.vb" Inherits="OrgStructDefaultSysBrowse" %>
  <%-- select Department --%>
  <asp:ObjectDataSource ID="dtsOrgStructDefaultSystems" runat="server" TypeName="OrgStructManager" DataObjectTypeName="OrgStruct" SelectMethod="GetOrgStructDefaultSystems" SortParameterName="rStrSort">
    <SelectParameters>
       <asp:QueryStringParameter Name="rStrCode"               QueryStringField="id"   Type="String" />
       <asp:QueryStringParameter Name="rStrOrgStructName"      Type="String" />
       <asp:QueryStringParameter Name="rStrDepartmentName"     Type="String" />
       <asp:QueryStringParameter Name="rStrStatus"             Type="String" DefaultValue="A"  />
       <asp:Parameter            Name="rObjMessage"            Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>  

        <%-- OrgStruct status --%>
  <asp:ObjectDataSource ID="dtsDefaultSystemList" runat="server" SelectMethod="GetDefaultSystemList" TypeName="OrgStructManager">
  
  </asp:ObjectDataSource>

  <asp:HiddenField runat="server" ID="txtOrgStructCode" />

  <%-- grid --%>
  <asp:UpdatePanel ID="udpOrgStructDefaultSystemBrowse" runat="server" >
  <ContentTemplate> 
        
    <table style="width:100%">
      <tr>
        <td  class="cssLabel">
          <asp:label ID="lblDepartment" runat="server" Text="Department" Width="250px" />
            <asp:HiddenField runat="server" ID="txtDeptDeleted" />
        </td>
        
        
      </tr>
        <tr>
            <td>
       <%-- DataSourceID="dtsOrgStructDefaultSystems" --%>
        <UserDefined:CustomGridview id="gvwOrgStructDefaultSystemBrowse" runat="server" 
                    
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
           <asp:TemplateField HeaderText="Code" SortExpression="" ItemStyle-Width ="80px" Visible="false" >
            <EditItemTemplate >
                <asp:label ID="lblCode" runat="server" Text='<%# Eval("Default_System_Code") %>' Width="80px"/>
            </EditItemTemplate>
            <ItemTemplate >
                 <asp:label ID="lblCode" runat="server" Text='<%# Eval("Default_System_Code") %>' Width="80px"/>
            </ItemTemplate>
          </asp:TemplateField> 
          <asp:TemplateField HeaderText="Default System" SortExpression="" >
            <EditItemTemplate >
                <asp:TextBox ID="txtDescription"         runat="server"  Text='<%# Bind("Default_System_Desc") %>'     style="min-width:250px;width:100%;"      class="cssTextBoxMandatory" MaxLength ="50" />
                <%-- Description Validation --%>
                <asp:RequiredFieldValidator ID="rfvDescription" runat="server" ControlToValidate="txtDescription" ErrorMessage="Please enter description" Display="None"  Enabled = "false" />
                <ajaxToolkit:ValidatorCalloutExtender ID="vceDescription" runat="Server" TargetControlID="rfvDescription"  CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                
            </EditItemTemplate>
            <ItemTemplate >
                <asp:Label    ID="lblDescription"     runat="server"  Text='<%# Bind("Default_System_Desc") %>'    Visible='<%# Not CBool(IsInEditMode) %>'   style="min-width:250px;width:100%;"   />
                 <asp:TextBox ID="txtDescription"     runat="server"  Text='<%# Bind("Default_System_Desc") %>'    Visible='<%# IsInEditMode %>'     class="cssTextBoxMandatory" MaxLength ="50" style="min-width:250px;width:100%;" />
                <%-- Description Validation --%>
                <asp:RequiredFieldValidator ID="rfvDescription" runat="server" ControlToValidate="txtDescription" ErrorMessage="Please enter description" Display="None"  Enabled = "false" />
                <ajaxToolkit:ValidatorCalloutExtender ID="vceDescription" runat="Server" TargetControlID="rfvDescription"  CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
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
         <asp:Panel ID="pnlAddNewDefaultSystemTitle" runat="server" Visible = "false" >
          <table>
            <tr>
              
              <td class="cssLabel" ><asp:label ID="lblDescriptionTitle" runat="server" Text="System"/></td>
              
            </tr>
          </table>
        </asp:Panel>
        <asp:Panel ID="pnlAddNewDefaultSystem" runat="server" Visible = "false"  >
          <table style="width:100%;">
            <tr>
            
              <td>
                <asp:DropDownList ID="lstDefaultSystemNew" runat="server" DataSourceID="dtsDefaultSystemList" DataTextField="System_Description" DataValueField="System_Code"  class="cssDropdownMandatory" style="min-width:250px;width:100%;"    />
                <%-- Status Validation --%>
                <asp:RequiredFieldValidator ID="rfvDefaultSystemNew" runat="server" ControlToValidate="lstDefaultSystemNew" ErrorMessage="Please Select Application" Display="None"  Enabled = "false" />
                <ajaxToolkit:ValidatorCalloutExtender ID="vceDefaultSystemNew" runat="Server" TargetControlID="rfvDefaultSystemNew"  CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
              </td>

              <td style="width:30px;">
                <asp:ImageButton ID="btnAddNew" runat="server"    ImageUrl="~/images/gridview/add.png" OnClick="btnAddDepartment_Click"  />
                </td>
                <td style="width:30px;">
                <asp:ImageButton ID="btnCancel" runat="server"    ImageUrl="~/images/gridview/cancel.png" OnClick ="btnCancelDepartment_Click" CausesValidation="false" />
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
    </table>
    
          
  </ContentTemplate>
  </asp:UpdatePanel>              
