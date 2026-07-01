<%@ Control Language="VB" AutoEventWireup="false" CodeBehind="StandardUserGroupBrowse.ascx.vb" Inherits="StandardUserGroupBrowse" %>


<%-- select security user and group --%>
<asp:ObjectDataSource ID="dtsUserGroupBrowse" runat="server" TypeName="StandardUserManager" DataObjectTypeName="StandardUser" SelectMethod="GetUserGroups" SortParameterName="rStrSort">
    <SelectParameters>
        <asp:QueryStringParameter Name="rStrSystemCode" QueryStringField="t" Type="String" />
        <asp:ControlParameter Name="rStrUserID" ControlID="txtUserID" DefaultValue="____________________" />
        <asp:QueryStringParameter Name="rStrSourceTableType" QueryStringField="sourceTable" Type="String" />
        <asp:Parameter Name="rObjMessage" Type="Object" Direction="ReturnValue" />
    </SelectParameters>
</asp:ObjectDataSource>

<asp:ObjectDataSource ID="dtsMasterUserGroups" runat="server" SelectMethod="GetMasterList" TypeName="StandardUserManager">
    <SelectParameters>
        <asp:QueryStringParameter Name="rStrSystemCode" QueryStringField="t" Type="String" />
        <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="MASTERUSERGROUP" Type="String" />
    </SelectParameters>
</asp:ObjectDataSource>


<asp:HiddenField runat="server" ID="txtSystemCode" />
<asp:HiddenField runat="server" ID="txtUserID" />
<asp:HiddenField runat="server" ID="txtSourceTable" />

<%-- grid --%>
<asp:UpdatePanel ID="udpUserGroupBrowse" runat="server">
    <contenttemplate> 
        <table style="width:100%;">
             <tr class="row trRow" runat="server" id="trUserGrp">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="Label1" runat="server" Text="User Role" />
                    </td>
                    <td class="col-12 col-md-9">
                        <asp:Button runat="server" CssClass="cssButton" Style="margin-bottom: 5px" ID="btnAddUserGrp" Text="Add" CausesValidation="false" />
                           <ajaxToolkit:ModalPopupExtender ID="mpeUserGroup" runat="server" TargetControlID="btnAddUserGrp" PopupControlID="pnlUserGroup"
                            OkControlID="btnUserGroupOK" CancelControlID="btnUserGroupCancel"
                            BackgroundCssClass="cssPopupModalBackground" />

                       <asp:Panel ID="pnlUserGroup" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none;">
                            <div class="modal-content rounded-0" style="height: 100%;">

                                <div class="modal-header">

                                    <h2 class="modal-title">Select User Role</h2>

                                </div>
                                <div class="modal-body modal-scroll">
                                    <div class="container-fluid">

                      
                             <UserDefined:CustomGridview ID="gvwUserGroup" runat="server"
                                            DataSourceID="dtsMasterUserGroups"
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
                                                        <asp:CheckBox ID="chkSelect" runat="server" Width="20px" />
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
                                                        <asp:Label ID="lblRemark_gvwUserGroup" runat="server" Text='<%# Bind("Remark") %>' />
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
                                                <asp:Label ID="lblDescription_gvwUserGroupSelected" Width="200px" runat="server" Text='<%# Bind("Group_Desc") %>' />
                                                <asp:HiddenField ID="txtDescription_gvwUserGroupSelected" runat="server" Value='<%# Bind("Group_Desc") %>' />
                                                <asp:HiddenField ID="txtCode_gvwUserGroupSelected" runat="server" Value='<%# Bind("Group_Code") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Description">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRemark_gvwUserGroupSelected"  runat="server" Text='<%# Bind("Group_Remark") %>' />
                                                <asp:HiddenField ID="txtRemark_gvwUserGroupSelected" runat="server" Value='<%# Bind("Group_Remark") %>' />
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
    <tr runat="server" id="trUserGroup" style="display: none">
      <td valign="top" Width="200px">
        <asp:label ID="lblUserRole" runat="server" Text="User Role" />
        
      </td>
      <td>
  <UserDefined:CustomGridview id="gvwUserGroupBrowse" runat="server" 
                 
                CellPadding="4"  
                PagerSettings-Position="Top"                   
                GridLines="Both" 
                AllowPaging="True" 
                PageSize="10"
                DataKeyNames="Group_Code" 
                AllowSorting="true"
                EmptyDataText="There is no record found"                                           
                AutoGenerateColumns="false"                                                                                 
                CssClass="table table-bordered table-condensed table-hover" 
                HeaderStyle-CssClass="cssGridViewHeader" 
                RowStyle-CssClass="cssGridViewRow"
                AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                PagerStyle-CssClass="cssGridPager"
                EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                Width="400px">            
    <Columns>

       <asp:TemplateField HeaderText="Code" SortExpression="Group_Code" ItemStyle-Width ="100px" Visible="false" >
              <ItemTemplate >
                <asp:Label ID="lblUserGroupCode" runat="server" Text='<%# Bind("Group_Code")%>' />
              </ItemTemplate>
            </asp:TemplateField> 
            <asp:TemplateField HeaderText="Description" SortExpression="Group_Desc" ItemStyle-Width ="300px">
              <ItemTemplate >
                <asp:Label  ID="lblUserGroupDesc" runat="server" Text='<%# Bind("Group_Desc")%>' />
                <asp:DropDownList ID="lstUserGroup" runat="server" DataSourceID="dtsMasterUserGroups" DataTextField="Description" DataValueField="Code" Width="350px" class="cssDropdownMandatory" OnDataBound="lstUserGroup_DataBound"   OnSelectedIndexChanged="lstUserGroup_SelectedIndexChanged" AutoPostBack ="true"  />
                <asp:RequiredFieldValidator ID="rfvUserGroup" runat="server" ControlToValidate="lstUserGroup" ErrorMessage="Please select User Group" Display="None"/>
                <ajaxToolkit:ValidatorCalloutExtender ID="vceUserGroup" runat="Server" TargetControlID="rfvUserGroup" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
 
            </ItemTemplate>
            
            </asp:TemplateField> 
            <asp:TemplateField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="60px" ItemStyle-HorizontalAlign="Center" >
              <ItemTemplate >
                <asp:ImageButton ID="btnDeleteUserGroup" runat="server" ImageUrl="~/images/gridview/delete.png" CommandName="Delete" OnClick="btnDeleteUserGroup_Click" CausesValidation="false" />
              </ItemTemplate>
            </asp:TemplateField> 
    </Columns>  
  </UserDefined:CustomGridview>
         </td>
      <td valign="top">
        <asp:Button ID="btnAddNewUserGroup" runat="server" Text="Add New" OnClick="btnAddNewUserGroup_Click" class="cssButton" Visible="false" CausesValidation="False" />        
         <asp:Label ID="lblUserGroupValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
      </td>
    </tr>
  </table>
</contenttemplate>
</asp:UpdatePanel>

<%-- animation 
<ajaxToolkit:UpdatePanelAnimationExtender runat="server" TargetControlID="udpSecurityUserGroup">
<Animations>
  <OnUpdating>
    <Sequence><HideAction AnimationTarget="imgSpinner" visible="true" /><Parallel Duration="0.1"><FadeOut MinimumOpacity=".5" /></Parallel></Sequence>
  </OnUpdating>
  <OnUpdated>
    <Sequence><Parallel Duration="0.1"><FadeIn MinimumOpacity=".5" /></Parallel><HideAction AnimationTarget="imgSpinner" /></Sequence>
  </OnUpdated>
</Animations>          
</ajaxToolkit:UpdatePanelAnimationExtender>
--%>      