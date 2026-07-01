<%@ Control Language="VB" AutoEventWireup="false" CodeBehind="HDPTechnicianGroupBrowse.ascx.vb" Inherits="HDPTechnicianGroupBrowse" %>

<%-- select Master UserRole --%>

<asp:ObjectDataSource ID="dtsTechnicianGroupList" runat="server" SelectMethod="GetTechnicianRoleList" TypeName="HDPManager">
    <SelectParameters>
       <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"   Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

<asp:HiddenField runat="server" ID="txtSystemCode" />
<asp:HiddenField runat="server" ID="txtUserID" />
<asp:HiddenField runat="server" ID="txtSourceTable" />

<%-- grid --%>
<asp:UpdatePanel ID="udpUserRoleBrowse" runat="server">
<ContentTemplate> 
  <table style="width:100%;">
       <tr class="row trRow" runat="server" id="trUserGrp">
                     <td class="cssLabel col-12 col-sm-6 inlineLabel" >
                        <asp:Label width="180px" ID="Label1" runat="server" Text="Role" />
                    </td>
                    <td class="col-12 col-md-9">
                        <asp:Button ID="btnAddUserGrp" runat="server" CausesValidation="false" CssClass="cssButton" Style="margin-bottom: 5px" Text="Add" />
                            <ajaxToolkit:ModalPopupExtender ID="mpeUserGroup" runat="server" BackgroundCssClass="cssPopupModalBackground" CancelControlID="btnUserGroupCancel" OkControlID="btnUserGroupOK" PopupControlID="pnlUserGroup" TargetControlID="btnAddUserGrp" />

                              <asp:Panel ID="pnlUserGroup" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none;">
                            <div class="modal-content rounded-0" style="height: 100%;">
                                <div class="modal-header">
                                    <h2 class="modal-title">Select Role</h2>
                                </div>
                                <div class="modal-body modal-scroll">
                                    <div class="container-fluid">
                                         <UserDefined:CustomGridview ID="gvwUserGroup" runat="server"
                                                        DataSourceID="dtsTechnicianGroupList"
                                                        CellPadding="4"
                                                        PagerSettings-Position="Top"
                                                        GridLines="Both"
                                                        AllowPaging="False"
                                                        PageSize="10"
                                                        DataKeyNames="Code"
                                                        AllowSorting="true"
                                                        EmptyDataText="There is no record found"
                                                        AutoGenerateColumns="false"
                                                        CssClass="table table-bordered table-condensed table-hover"
                                                        HeaderStyle-CssClass="cssGridViewHeader"
                                                        RowStyle-CssClass="cssGridViewRow"
                                                        AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                                                        PagerStyle-CssClass="cssGridPager"
                                                        OnRowDataBound="gvwUserGroup_RowDataBound"
                                                        EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="" ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">

                                                                <ItemTemplate>
                                                                    <asp:CheckBox ID="chkSelect" runat="server" Width="20px"/>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Role" SortExpression="Group_Desc">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblDescription_gvwUserGroup" Width="200px" runat="server" Text='<%# Bind("Description") %>' />
                                                                    <asp:HiddenField ID="txtDescription_gvwUserGroup" runat="server" Value='<%# Bind("Description") %>' />
                                                                    <asp:HiddenField ID="txtCode_gvwUserGroup" runat="server" Value='<%# Bind("Code") %>' />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Description">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblRemark_gvwUserGroup"  runat="server" Text='<%# Bind("Remark") %>' />
                                                                    <asp:HiddenField ID="txtRemark_gvwUserGroup" runat="server" Value='<%# Bind("Remark") %>' />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                        </Columns>
                                                    </UserDefined:CustomGridview>
                                 </div>
                                 
                                </div>
                                   <div class="modal-footer">
                                        <div class="mx-auto">
                                            <asp:Button ID="btnUserGroupOK" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonOK, "OK") %>' class="cssButton" CausesValidation="false" OnClick="btnUserGroupOK_Click" UseSubmitBehavior="false" />
                                            <asp:Button ID="btnUserGroupCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel") %>' class="cssButton" CausesValidation="false" />
                                        </div>
                                    </div>
                            </div>
                        </asp:Panel>


                       <UserDefined:CustomGridview ID="gvwUserGroupSelected" runat="server"
                                    CellPadding="4"
                                    PagerSettings-Position="Top"
                                    GridLines="Both"
                                    AllowPaging="False"
                                    PageSize="10"
                                    AllowSorting="false"
                                    EmptyDataText=""
                                    AutoGenerateColumns="false"
                                    CssClass="table table-bordered table-condensed table-hover"
                                    HeaderStyle-CssClass="cssGridViewHeader"
                                    OnRowDataBound="gvwUserGroupSelected_RowDataBound"
                                    RowStyle-CssClass="cssGridViewRow"
                                    AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                                    PagerStyle-CssClass="cssGridPager"
                                    EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">
                                    <Columns>

                                        <asp:TemplateField HeaderText="Role">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescription_gvwUserGroupSelected" Width="200px" runat="server" Text='<%# Bind("Role_Name") %>' />
                                                <asp:HiddenField ID="txtDescription_gvwUserGroupSelected" runat="server" Value='<%# Bind("Role_Name") %>' />
                                                <asp:HiddenField ID="txtCode_gvwUserGroupSelected" runat="server" Value='<%# Bind("Role_ID") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Description">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRemark_gvwUserGroupSelected"  runat="server" Text='<%# Bind("Role_Desc") %>' />
                                                <asp:HiddenField ID="txtRemark_gvwUserGroupSelected" runat="server" Value='<%# Bind("Role_Desc") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="" ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">

                                            <ItemTemplate>
                                                <asp:Button runat="server" CssClass="cssButton" ID="btnUserGroupSelectedDelete" Text="Remove" OnClick="btnUserGroupSelectedDelete_Click" CausesValidation="false" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                </UserDefined:CustomGridview>

                    </td>
                    <td valign="top">
                        
                    </td>
                </tr>

    <tr style ="display:none">
      <td valign="top" Width="180px">
        <asp:label ID="lblUserRole" runat="server" Text="User Role" />
        
      </td>
      <td>
        <UserDefined:CustomGridview id="gvwUserRoleBrowse" runat="server" 
                  CellPadding="4"  
                  PagerSettings-Position="Top"                   
                  GridLines="Both" 
                  AllowPaging="False" 
                  PageSize="10"
                  DataKeyNames="Role_ID" 
                  AllowSorting="False"
                  EmptyDataText="There is no record found"                                           
                  AutoGenerateColumns="False"                                                                                 
                  CssClass="table table-bordered table-condensed table-hover" 
                  HeaderStyle-CssClass="cssGridViewHeader" 
                  RowStyle-CssClass="cssGridViewRow"
                  AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                  PagerStyle-CssClass="cssGridPager"
                  EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                  Width="400px">            
          <Columns>
            <asp:TemplateField HeaderText="Code" SortExpression="UserRole_Code" ItemStyle-Width ="100px" Visible="false" >
              <ItemTemplate >
                <asp:Label ID="lblUserRoleCode" runat="server" Text='<%# Bind("Role_ID")%>' />
              </ItemTemplate>
            </asp:TemplateField> 
            <asp:TemplateField HeaderText="Description" SortExpression="UserRole_Desc" ItemStyle-Width ="300px">
              <ItemTemplate >
                <asp:Label  ID="lblUserRoleDesc" runat="server" Text='<%# Bind("Role_Name")%>' />
                <asp:DropDownList ID="lstUserRole" runat="server" DataSourceID="dtsTechnicianGroupList" DataTextField="Description" DataValueField="Code" Width="350px" class="cssDropdownMandatory" OnDataBound="lstUserRole_DataBound"   OnSelectedIndexChanged="lstUserRole_SelectedIndexChanged" AutoPostBack ="true"  />
                <asp:RequiredFieldValidator ID="rfvUserRole" runat="server" ControlToValidate="lstUserRole" ErrorMessage="Please select User Role" Display="None"/>
                <ajaxToolkit:ValidatorCalloutExtender ID="vceUserRole" runat="Server" TargetControlID="rfvUserRole" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
               <%--   <asp:CustomValidator ID="cvUserRoleNewDuplicate" runat="server" ControlToValidate="lstUserRole" ErrorMessage="Duplicate User Role" Display="None" OnServerValidate="cvUserRoleNewDuplicate_OnServerValidate"/>
                <ajaxToolkit:ValidatorCalloutExtender ID="vceUserRoleNewDuplicate" runat="Server" TargetControlID="cvUserRoleNewDuplicate" />
              --%>
            </ItemTemplate>
            
            </asp:TemplateField> 
            <asp:TemplateField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="60px" ItemStyle-HorizontalAlign="Center" >
              <ItemTemplate >
                <asp:ImageButton ID="btnDeleteUserRole" runat="server" ImageUrl="~/images/gridview/delete.png" CommandName="Delete" OnClick="btnDeleteUserRole_Click" CausesValidation="false"  />
              </ItemTemplate>
            </asp:TemplateField> 
          </Columns>  
        </UserDefined:CustomGridview>
      <%--
        <asp:Panel ID="pnlAddNewUserRole" runat="server" Visible="False"  >
          <table>
            <tr>
              <td>
                <asp:DropDownList ID="lstUserRole" runat="server" DataSourceID="dtsUserRoleList" DataTextField="Description" DataValueField="Code" Width="350px" class="cssDropdownMandatory" OnDataBound="lstUserRole_DataBound"/>
                <asp:RequiredFieldValidator ID="rfvUserRole" runat="server" ControlToValidate="lstUserRole" ErrorMessage="Please select User Role" Display="None"/>
                <ajaxToolkit:ValidatorCalloutExtender ID="vceUserRole" runat="Server" TargetControlID="rfvUserRole" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
                <asp:CustomValidator ID="cvUserRoleNewDuplicate" runat="server" ControlToValidate="lstUserRole" ErrorMessage="Duplicate User Role" Display="None" OnServerValidate="cvUserRoleNewDuplicate_OnServerValidate"/>
                <ajaxToolkit:ValidatorCalloutExtender ID="vceUserRoleNewDuplicate" runat="Server" TargetControlID="cvUserRoleNewDuplicate" />
              </td>
              <td>
                <asp:ImageButton ID="btnAddUserRole" runat="server"    ImageUrl="~/images/gridview/add.png"    OnClick="btnAddUserRole_Click" />
                <asp:ImageButton ID="btnCancelUserRole" runat="server"    ImageUrl="~/images/gridview/cancel.png" OnClick="btnCancelUserRole_Click"  CausesValidation="False" />
              </td>
            </tr>
          </table>
        </asp:Panel> --%>
      </td>
      <td valign="top">
        <asp:Button ID="btnAddNewUserRole" runat="server" Text="Add New" OnClick="btnAddNewUserRole_Click" class="cssButton" Visible="false" CausesValidation="False" />        
         <asp:Label ID="lblUserRoleValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
      </td>
    </tr>
  </table>
</ContentTemplate>
</asp:UpdatePanel>              
