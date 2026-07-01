<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="LockingBrowse.aspx.vb" Inherits="LockingBrowse"%>

<asp:Content ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager runat="server" />
  
  <%-- select lock --%>
  <asp:ObjectDataSource ID="dtsLocking" runat="server" TypeName="LockingManager" DeleteMethod="DeleteLocking" SelectMethod="GetLockings" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:ControlParameter ControlID="txtSearchUserID"     Name="rStrUserID"    Type="String" />
      <asp:ControlParameter ControlID="txtSearchUserName"   Name="rStrUserName"  Type="String" />
      <asp:ControlParameter ControlID="txtSearchRecordID"   Name="rStrRecordID"  Type="String" />
      <asp:ControlParameter ControlID="ddlSearchSectionID"  Name="rStrSectionID" Type="String" PropertyName="SelectedValue" />
      <asp:Parameter                                        Name="rObjMessage"   Type="Object" Direction="ReturnValue" />
    </SelectParameters>
    <DeleteParameters>
      <asp:Parameter Name="rStrSectionID" Type="String" />
      <asp:Parameter Name="rStrRecordID"  Type="String" />
      <asp:Parameter Name="rStrUserID"    Type="String" />
      <asp:Parameter Name="rObjMessage"   Type="Object" Direction="ReturnValue" />
    </DeleteParameters>  
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsMasterUserSectionOwners" runat="server" SelectMethod="GetCurrentUserSectionOwners" TypeName="UserManager" >
    <SelectParameters>
      <asp:Parameter Name="rObjMessage" Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>

  <asp:Label ID="lblPageTitle" runat="server" Text="Browse" CssClass="cssScreenTitle"/><br /><br />
  
  <%-- search --%>
  <asp:Panel runat="server" CssClass="cssSearchPanel" BorderWidth="1">
    <div class="cssSearchPanelDiv">
      <table>
      <tr>
        <td><asp:Label runat="server" ID="lblSearchPanel" Text="Search Panel" Font-Bold="true"/></td>
        <td></td>
        <td><asp:Image ID="imgSpinner" runat="server" ImageUrl="~/Images/spinner.gif" style="display:none" /></td>
      </tr>
      </table>               
      <table style="margin-top:10px">
      <tr>
        <td style="width:150px"><asp:Label ID="lblSection" runat="server" Text="Section"/></td>
        <td style="width:350px"><asp:DropDownList ID="ddlSearchSectionID" runat="server" DataSourceID="dtsMasterUserSectionOwners" DataTextField="xSectionDesc" DataValueField="Section_ID" Width="304px" class="cssDropdown" /></td>
        <td style="width:30px">&nbsp;</td>
        <td style="width:150px"><asp:Label ID="lblUserID" runat="server" Text="User ID"/></td>
        <td style="width:350px"><asp:TextBox ID="txtSearchUserID" runat="server" class="cssTextBox" Width="300px" MaxLength="12" /></td>
        <td style="width:10px">&nbsp;</td>
        <td></td>
        <td style="width:30px">&nbsp;</td>
      </tr>
      <tr>
        <td><asp:Label ID="lblRecordID" runat="server" Text="Record ID"/></td>
        <td><asp:TextBox ID="txtSearchRecordID" runat="server" class="cssTextBox" Width="300px" MaxLength="12" /></td>
        <td></td>
        <td><asp:Label ID="lblUserName" runat="server" Text="User Name"/></td>
        <td><asp:TextBox ID="txtSearchUserName" runat="server" class="cssTextBox" Width="300px" MaxLength="100" /></td>
        <td></td>
        <td><asp:Button ID="btnSearchLocking" runat="server" Text="Search"  OnClick="btnSearchLocking_Click" class="cssButton" /></td>
      </tr>      
      </table>    
    </div>
  </asp:Panel>
  
  <br />
    <asp:UpdatePanel ID="udpLocking" runat="server">
  <ContentTemplate> 
  <%-- buttons --%>
  <table cellpadding="0px" cellspacing="0px" style="margin-bottom:5px">
  <tr style="height:30px">
    <td style="width:100%; vertical-align:bottom"></td>
    <td style="text-align:right">
      <asp:Button ID="btnUnlock" runat="server" Text="Unlock"  OnClick="btnUnlock_Click" class="cssButton" />        
    </td>
    <td style="width:100px; text-align:center">      
    </td>
  </tr>
  </table>
  
  <!-- Unlock popup confirmation -->
  <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmUnlock" runat="server" TargetControlID="btnUnlock" DisplayModalPopupID="mpeUnlock"/>                   
  <ajaxtoolkit:ModalPopupExtender    ID="mpeUnlock"  runat="server" TargetControlID="btnUnlock" PopupControlID="pnlUnlock" OkControlID="btnUnlockOK" CancelControlID="btnUnlockCancel" BackgroundCssClass="cssPopupModalBackground" />

  <asp:Panel ID="pnlUnlock" runat="server" CssClass="cssModalPopup" Style="display: none">
    <table style="width:100%; text-align:left">
    <tr>
      <td style="width:50px"><asp:Image runat="server" ID="imgUnlockIcon" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
      <td><asp:Label runat="server" ID="lblUnlockTitle" Text="Confirmation"/></td>
    </tr>
    </table>
    .............................................................................................................................
    <br /><br />
    <center><asp:Literal runat="server" ID="litUnlockConfirmation" Text="Do you want to unlock the record(s)?"/></center>
    <div style="text-align: center;">
      <br><br>
      <asp:Button ID="btnUnlockOK"     runat="server" Text="Unlock" class="cssButton" />
      <asp:Button ID="btnUnlockCancel" runat="server" Text="Cancel" class="cssButton" />
    </div>
  </asp:Panel>                  
   
  <%-- grid --%>

      
    <UserDefined:CustomGridview id="gvwLocking" runat="server" 
                  DataSourceID="dtsLocking" 
                  CellPadding="4"
                  PagerSettings-Position="Top"                   
                  GridLines="Both" 
                  AllowPaging="True" 
                  PageSize="10"
                  DataKeyNames="Section_ID, Record_ID, User_ID" 
                  AllowSorting="True"
                  EmptyDataText="There is no record found"
                  AutoGenerateColumns="false"                                                                                 
                  CssClass="table table-bordered table-condensed table-hover" 
                  HeaderStyle-CssClass="cssGridViewHeader" 
                  RowStyle-CssClass="cssGridViewRow"
                  AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                  EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                  PagerStyle-CssClass="cssGridPager"
                  Width="100%">
      <Columns>
        <asp:BoundField DataField="Section_Desc" HeaderText="Section Description" HtmlEncode="false"  HeaderStyle-Width="300px" SortExpression="Section_ID"  HeaderStyle-HorizontalAlign="Left"/>
        <asp:BoundField DataField="Record_ID"    HeaderText="Record ID"           HtmlEncode="false"  HeaderStyle-Width="150px" SortExpression="Record_ID"   HeaderStyle-HorizontalAlign="Left"/>
        <asp:BoundField DataField="User_ID"      HeaderText="User ID"             HtmlEncode="false"  HeaderStyle-Width="150px" SortExpression="User_ID"     HeaderStyle-HorizontalAlign="Left"/>
        <asp:BoundField DataField="User_Name"    HeaderText="User Name"           HtmlEncode="false"  HeaderStyle-Width="250px" SortExpression="User_Name"   HeaderStyle-HorizontalAlign="Left"/>
        <asp:BoundField DataField="Locked_Date"  HeaderText="Locked Date ▲"       HtmlEncode="false"  HeaderStyle-Width="250px" SortExpression="Locked_Date" HeaderStyle-HorizontalAlign="Left"/>
       
        <asp:TemplateField ControlStyle-Width="30px"  HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
          <HeaderTemplate>
            <asp:CheckBox ID="chkSelectAll" Tooltip="Select / Unselect All" AutoPostBack ="true" OnCheckedChanged="gvwLocking_CheckAll" runat = "server" />
          </HeaderTemplate>        
          <ItemTemplate>
            <asp:CheckBox ID="chkUnlock" runat="server" />
          </ItemTemplate>
        </asp:TemplateField>
      </Columns>  
    </UserDefined:CustomGridview>
        
  </ContentTemplate>
  <Triggers>
    <asp:AsyncPostBackTrigger ControlID="btnSearchLocking" EventName="Click" />
  </Triggers>
  </asp:UpdatePanel>              

  <%-- animation --%>
  <ajaxToolkit:UpdatePanelAnimationExtender runat="server" TargetControlID="udpLocking">
  <Animations>
    <OnUpdating>
      <Sequence><HideAction AnimationTarget="imgSpinner" visible="true" /><Parallel Duration="0.1"><FadeOut MinimumOpacity=".5" /></Parallel></Sequence>
    </OnUpdating>
    <OnUpdated>
      <Sequence><Parallel Duration="0.1"><FadeIn MinimumOpacity=".5" /></Parallel><HideAction AnimationTarget="imgSpinner" /></Sequence>
    </OnUpdated>
  </Animations>                
  </ajaxToolkit:UpdatePanelAnimationExtender>
  
</asp:Content>