<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeFile="DisableUserAccess.aspx.vb" Inherits="DisableUserAccess" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" Runat="Server">

 <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select System Access --%>
  <asp:ObjectDataSource ID="dtsSystemAccess" runat="server" TypeName="SystemAccessManager" DataObjectTypeName="SystemAccess" SelectMethod="GetSystemAccessS" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:ControlParameter ControlID="txtSearchUserID"  Name="rStrUserID"  Type="String" />
      <asp:Parameter                                     Name="rObjMessage" Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>
  
  <asp:ObjectDataSource ID="dtsHODList" runat="server" SelectMethod="GetHODUserList" TypeName="RCSManager">
    <SelectParameters>
       <asp:ControlParameter ControlID="txtHiddenSystemCode"  Name="rStrSystemCode"  Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsEmployeeHODList" runat="server" SelectMethod="GetHODList" TypeName="UserManager">
   
  </asp:ObjectDataSource>
    
 <asp:ObjectDataSource ID="dtsRequesterList" runat="server" SelectMethod="GetActiveEmployeeList" TypeName="UserManager"> 
  </asp:ObjectDataSource>
 
<asp:UpdatePanel ID="udpSystemAccess" runat="server" >
  <ContentTemplate>    
   <%-- buttons --%>
 <div class="buttons">
     <asp:Label ID="lblPageTitle" runat="server" Text="Browse" CssClass="cssScreenTitle"/> 
     <asp:Button ID="btnUpdateConnStatus" runat="server" Text="User Account Status" OnClick="btnUpdateConnStatus_Click" class="cssButtonLong" CausesValidation="false" />
    <asp:Button ID="btnPrintClearance" runat="server" Text="Print Clearance Report" OnClick="btnPrintClearance_Click" class="cssButtonLong" CausesValidation="false" />
     <asp:Button ID="btnDisable" runat="server" Text="Disable Account(s)"  OnClick="btnDisable_Click" class="cssButtonLong" />
     <asp:Button ID="btnDelete" runat="server" Text="Delete Account(s)"  OnClick="btnDelete_Click" class="cssButtonLong" Style="display:none"  />
     
   </div>
 <br /><br />

  <asp:HiddenField ID="txtHiddenSystemCode" runat="server" />

  <%-- search --%>
  <asp:Panel ID="pnlSearch" runat="server" CssClass="cssSearchPanel" BorderWidth="1" DefaultButton="btnSearch">
    <div class="cssSearchPanelDiv" width="100%">
      <table class ="cssSearchPanelTitle">
      <tr>
        <td><asp:Label runat="server" ID="lblSearchPanel" Text="Search Panel" Font-Bold="true"/></td>
        <td></td>
        <td><asp:Image ID="imgSpinner" runat="server" ImageUrl="~/Images/spinner.gif" style="display:none" /></td>
      </tr>
      </table>               
      <table style="margin-top:10px" width="100%">
        <tr>
          <td style="width:150px"><asp:Label ID="lblSearchUserID" runat="server" Text="Employee ID"/></td>
          <td style="width:300px"><asp:TextBox ID="txtSearchUserID" runat="server" class="cssTextBoxMandatory" Width="300px" MaxLength="12" />
             <asp:RequiredFieldValidator ID="rfvUserID" runat="server" ControlToValidate="txtSearchUserID" ErrorMessage="Please enter Employee ID information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceUserID1" runat="Server" TargetControlID="rfvUserID" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />                     
          </td>
          <td style="width:5px">&nbsp;</td>
          <td><asp:Button ID="btnSearch" runat="server" Text="Search"  OnClick="btnSearch_Click" class="cssButton" /></td>
          <td style="width:30px">&nbsp;</td>
           <td style="width:150px"><asp:Label ID="lblEmployeeName" runat="server" Text="Employee Name" Visible="false"/></td>
          <td style="width:300px"><asp:TextBox ID="txtEmployeeName" runat="server" class="cssTextBoxReadOnly" Width="300px" MaxLength="80" ReadOnly=true Visible="false"/>
           
        </tr>
      </table>    
    </div>
  </asp:Panel>
  <ajaxToolkit:CollapsiblePanelExtender ID="cpe" runat="Server"
    TargetControlID="pnlSearch"
    CollapsedSize="40"
    ExpandedSize="100"
    Collapsed="false" ScrollContents="false" 
    ExpandControlID="lblSearchPanel"
    CollapseControlID="lblSearchPanel"
    TextLabelID="lblSearchPanel"
    CollapsedText="Search Panel [+]"
    ExpandedText="Search Panel [-]" 
    ExpandDirection="Vertical" /> 
  <br />



  <table cellpadding="0px" cellspacing="0px" style="margin-bottom:5px">
  <tr>
   <td style="width:150px" colspan="7"><asp:Label ID="lblWarning" runat="server" Text="" CssClass="cssLabelError"/></td>
  </tr>
         <tr style="height:30px">
            <td class="cssLabel" width="300px"  style="vertical-align:bottom"><asp:label ID="lblEffectiveDate" Width="230px" runat="server" Text="Effective Date For Disable Account(s)" /></td>
            <td width="300px" style="width:100%">
               <asp:TextBox ID="txtEffectiveDate" runat="server" Width="90px" MaxLength="11"  class="cssTextBox" OnTextChanged="txtEffectiveDate_OnTextChanged" AutoPostBack="true" Text='<%# Bind("Effective_Date") %>'/>
              <%-- Active From Validation --%>          
              <ajaxToolkit:CalendarExtender ID="cexEffectiveDate" runat="server" PopupButtonID="imgCalEffectiveDate" TargetControlID="txtEffectiveDate" CssClass="cssCal"/>
              <asp:Image ID="imgCalEffectiveDate" ImageUrl="~/images/calendar/calendar.jpg" runat="server"/>           
              <asp:CustomValidator ID="cvEffectiveDate" runat="server" ErrorMessage="Please enter Joined Date in dd/mmm/yyyy format"  OnServerValidate="cvEffectiveDate_OnServerValidate" Display="None" ControlToValidate="txtEffectiveDate" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vceEffectiveDate" runat="Server" TargetControlID="cvEffectiveDate" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
              <asp:TextBox ID="txtEffectiveTime" runat="server" ValidationGroup="MKE"  Width="50px"   class="cssTextBox" Text='<%# Bind("Effective_Time") %>'></asp:TextBox>
              <ajaxToolkit:MaskedEditExtender ID="txtEffectiveTime_MaskedEditExtender" runat="server"
                Enabled="True" Mask="99:99" MaskType="Time" TargetControlID="txtEffectiveTime" UserTimeFormat="TwentyFourHour"
                CultureName="en-us" />
              <ajaxToolkit:MaskedEditValidator ID="txtEffectiveTime_MaskedEditValidator" runat="server"
                ControlExtender="txtEffectiveTime_MaskedEditExtender" ControlToValidate="txtEffectiveTime"
                ValidationGroup="MKE" Display="Dynamic" EmptyValueBlurredText="" EmptyValueMessage="Please enter a valid 24H. (HH:mm)"
                InvalidValueMessage="Invalid time entered." IsValidEmpty="true" TooltipMessage="Enter a valid 24H time. (HH:mm)" />
            </td>
    <%--<td style="width:100%; vertical-align:bottom"></td>--%>
    <td style="text-align:right"> 
    </td>
    <td style="width:10px; text-align:center">&nbsp;</td>
    <td style="text-align:right"> 
    </td>
    <td style="width:10px; text-align:center">&nbsp;</td>
    <td style="text-align:right"> 
    </td>
    <td style="width:10px; text-align:center">&nbsp;</td>
    <td style="text-align:right"> 
    </td>
  </tr>
  </table>
  
  <!-- Disable Account confirmation -->     
  <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDisable" runat="server" TargetControlID="btnDisable" DisplayModalPopupID="mpeDisable" />                   
  <ajaxtoolkit:ModalPopupExtender    ID="mpeDisable"  runat="server" TargetControlID="btnDisable" PopupControlID="pnlDisable" OkControlID="btnDisableOK" CancelControlID="btnDisableCancel" BackgroundCssClass="cssPopupModalBackground" />

  <asp:Panel ID="pnlDisable" runat="server" CssClass="cssModalPopup" Style="display: none">
    <table style="width:100%; text-align:left">
    <tr>
      <td style="width:50px"><asp:Image runat="server" ID="imgDisableIcon" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
      <td><asp:Label runat="server" ID="lblDisableTitle" Text="Confirmation"/></td>
    </tr>
    </table>
    .............................................................................................................................
    <br /><br />
    <center><asp:Literal runat="server" ID="litDisableConfirmation" Text="Do you want to disable selected account(s)?"/></center>
    <div style="text-align: center;">
      <br><br>
      <asp:Button ID="btnDisableOK"     runat="server" Text="Disable" class="cssButton" />
      <asp:Button ID="btnDisableCancel" runat="server" Text="Cancel" class="cssButton" />
    </div>
  </asp:Panel> 
  
  
  <!-- Delete Account confirmation -->     
  <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDelete" DisplayModalPopupID="mpeDelete" />                   
  <ajaxtoolkit:ModalPopupExtender    ID="mpeDelete"  runat="server" TargetControlID="btnDelete" PopupControlID="pnlDelete" OKControlID="btnDeleteOK" CancelControlID="btnDeleteCancel" BackgroundCssClass="cssPopupModalBackground" />

  <asp:Panel ID="pnlDelete" runat="server" CssClass="cssModalPopup" Style="display: none">
    
    <table style="width:100%; text-align:left">
    <tr>
      <td style="width:50px"><asp:Image runat="server" ID="imgDeleteIcon" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
      <td><asp:Label runat="server" ID="lblDeleteTitle" Text="Confirmation"/></td>
    </tr>
    </table>
    .............................................................................................................................
    <br /><br />
    <center><asp:Literal runat="server" ID="litDeleteConfirmation" Text="Selected account(s) will be permanently deleted from the application. You won't be able to undo the changes. "/></center>
    <div style="text-align: center;">
      <br />
      <%--<asp:CheckBox ID="chkConfirmDelete" Text="I agree to permanently delete the selected account(s) and already checked that the account(s) is not in used." runat="server" OnCheckedChanged="chkConfirmDelete_CheckedChanged" AutoPostBack="true" />
      <asp:TextBox ID="txtConfirmDelete" runat="server" text="" ></asp:TextBox>
      <asp:RequiredFieldValidator ID="rfvConfirmDelete" runat="server" ControlToValidate="txtConfirmDelete" ErrorMessage="Please enter reason" Display="None" Enabled ="true"  />
      <ajaxToolkit:ValidatorCalloutExtender ID="vceConfirmDelete" runat="Server" TargetControlID="rfvConfirmDelete" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
      --%><br /><br />
      <asp:Button ID="btnDeleteOK"     runat="server" Text="Delete" class="cssButton" CausesValidation="true"  />
      <asp:Button ID="btnDeleteCancel" runat="server" Text="Cancel" class="cssButton" CausesValidation="false"/>
    </div>
   </asp:Panel> 

  
  <%-- grid --%>
</ContentTemplate>
</asp:UpdatePanel>




 <asp:UpdatePanel ID="udpSystemAccessGrid" runat="server" UpdateMode="Conditional">
  <ContentTemplate> 
    <UserDefined:CustomGridview id="gvwSystemAccess" runat="server" 
                  DataSourceID="dtsSystemAccess" 
                  CellPadding="4"  
                  PagerSettings-Position="Top"                   
                  GridLines="Both" 
                  AllowPaging="False" 
                  PageSize="10"
                  DataKeyNames="System_Code" 
                  AllowSorting="true"
                  EmptyDataText="There is no record found"                                           
                  AutoGenerateColumns="false"                                                                                 
                  CssClass="cssGridView" 
                  HeaderStyle-CssClass="cssGridViewHeader" 
                  RowStyle-CssClass="cssGridViewRow"
                  AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                  PagerStyle-CssClass="cssGridPager"
                  EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">            
      <Columns>
        <asp:TemplateField HeaderText="User ID" SortExpression="User_ID_Value" >
          <ItemTemplate >
              <asp:Label       ID="lblUserID"     runat="server" Text='<%# Bind("User_ID_Value") %>'  />
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="Sys Desc" SortExpression="System_Description" >
          <ItemTemplate >
              <asp:Label       ID="lblSystemDesc"     runat="server" Text='<%# Bind("System_Description") %>'  />
              <asp:HiddenField ID="txtSystemCode"      runat="server"  Value='<%# Bind("System_Code") %>'/>
              <asp:HiddenField ID="txtCompanyCode"      runat="server"  Value='<%# Bind("Company_Code") %>'/>
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="Company" SortExpression="System_CompanyName" ItemStyle-Width ="300px">
          <ItemTemplate >
              <asp:Label       ID="lblSystemCompany"     runat="server" Text='<%# Bind("System_CompanyName") %>' />
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="Conn Status" ItemStyle-Width ="123px">
          <ItemTemplate >
            <asp:Label       ID="lblConnStatus"     runat="server" Text='<%# Bind("Conn_Status") %>' />
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="" ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" >
          <HeaderTemplate>
            <asp:Checkbox ID="chkSelectAll" runat="server"  Width="20px" OnCheckedChanged="chkSelectAll_CheckedChanged" AutoPostBack="true" />
          </HeaderTemplate>
          <ItemTemplate >
            <asp:Checkbox ID="chkDefaultValue" runat="server"  Width="20px" OnCheckedChanged="chkDefaultValue_CheckedChanged" AutoPostBack="true" />
          </ItemTemplate>
        </asp:TemplateField >
      </Columns>  
    </UserDefined:CustomGridview>
  </ContentTemplate>

  </asp:UpdatePanel>    
  
  <!-- Print popup confirmation -->
  <asp:Button runat="server" ID="btnPrintReportPopupHidden" style="display: none" />
  <ajaxtoolkit:ModalPopupExtender    ID="mpePrintReport"  runat="server" TargetControlID="btnPrintReportPopupHidden" PopupControlID="pnlPrintReport" CancelControlID="btnPrintReportHidden" BackgroundCssClass="cssPopupModalBackground" />

  <asp:Panel ID="pnlPrintReport" runat="server" CssClass="cssModalPopup" Style="display: none">
    <table style="width:100%; text-align:left">
    <tr>
      <td style="width:50px"><asp:Image runat="server" ID="imgResetPasswordIcon" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
      <td><asp:Label runat="server" ID="lblPrintReportTitle" Text="Confirmation"/></td>
    </tr>
    </table>
    .............................................................................................................................
    <br /><br />
    <center><asp:Literal runat="server" ID="litPrintReportConfirmation" Text="Do you want to print Employee Access Rights Clearance report for this user?"/></center>
    <div style="text-align: center;">
      <br /><br />
      <asp:Button ID="btnPrintReportOK"     runat="server" Text="OK"     class="cssButton" OnClick="btnPrintReportOK_Click" />
      <asp:Button ID="btnPrintReportCancel" runat="server" Text="Cancel" class="cssButton" OnClick="btnPrintReportCancel_Click" />
      <asp:Button ID="btnPrintReportHidden" runat="server" Text="Cancel" class="cssButton" Style="display:none" />
      
    </div>
  </asp:Panel>
  
  <!-- Print popup confirmation -->
  <asp:Button runat="server" ID="btnPrintClearancePopupHidden" style="display: none" />
  <ajaxtoolkit:ModalPopupExtender    ID="mpePrintClearance"  runat="server" TargetControlID="btnPrintClearancePopupHidden" PopupControlID="pnlPrintClearance" CancelControlID="btnPrintClearanceCancel" BackgroundCssClass="cssPopupModalBackground" />

  <asp:Panel ID="pnlPrintClearance" runat="server" CssClass="cssModalPopup" Style="display: none">
    <table style="width:100%; text-align:left">
    <tr>
      <td style="width:50px"><asp:Image runat="server" ID="Image1" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
      <td><asp:Label runat="server" ID="lblPrintClearanceTitle" Text="Confirmation"/></td>
    </tr>
    </table>
    .............................................................................................................................
    <br /><br />
    <center><asp:Literal runat="server" ID="litPrintClearanceConfirmation" Text="Do you want to print Employee Access Rights Clearance report for this user?"/></center>
    <div style="text-align: center;">
      <br /><br />
      <asp:Button ID="btnPrintClearanceOK"     runat="server" Text="OK"     class="cssButton" OnClick="btnPrintClearanceOK_Click" />
      <asp:Button ID="btnPrintClearanceCancel" runat="server" Text="Cancel" class="cssButton"  />
     
      
    </div>
  </asp:Panel>
  
  <!-- RCS HOD replacement confirmation -->
  <asp:Button runat="server" ID="btnRefreshHODList" style="display: none" />
  <asp:Button runat="server" ID="btnHODReplacementPopupHidden" style="display: none" />
  <ajaxtoolkit:ModalPopupExtender    ID="mpeHODReplacement"  runat="server" TargetControlID="btnHODReplacementPopupHidden" PopupControlID="pnlHODReplacement" CancelControlID="btnHODReplacementCancel" BackgroundCssClass="cssPopupModalBackground" />

  <asp:Panel ID="pnlHODReplacement" runat="server" CssClass="cssModalPopup" Style="display: none">
  <asp:UpdatePanel ID="udpHODReplacement" runat="server" updatemode="Conditional">
  <ContentTemplate>
    <asp:HiddenField ID="txtRCSHODReplacementList" runat="server" />
  <asp:HiddenField ID="txtRCSSystemList" runat="server" />
  <asp:HiddenField ID="txtRCSHODReplacement" runat="server" />
    <table style="width:100%; text-align:left">
    <tr>
      <td style="width:50px"><asp:Image runat="server" ID="imgHODReplacement" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
      <td><asp:Label runat="server" ID="lblHODReplacementTitle" Text="Confirmation"/></td>
    </tr>
    </table>
    .............................................................................................................................
    <br /><br />
    <center><asp:Literal runat="server" ID="litHODInfo" Text="Deactivate User"/>
    <br />
    <center><asp:Literal runat="server" ID="litHODReplacementConfirmation" Text="Head of Department (Replacement)      "/>
    <asp:DropDownList ID="lstHODReplacement" runat="server" DataSourceID="dtsHODList"  DataTextField="Description" DataValueField="Code" Width="204px" class="cssDropdownMandatory" OnDataBound="lstHODReplacement_DropDownCode_DataBound"  >
          </asp:DropDownList>
    
    </center>
    <br /><br />
    <center>
    
    
<%--          <asp:RequiredFieldValidator ID="rfvHODReplacement" runat="server" ControlToValidate="lstHODReplacement" ErrorMessage="Please select Head of Department fot the replacement" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceHODReplacement" runat="Server" TargetControlID="rfvHODReplacement" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
--%>          
         </center>
    <div style="text-align: center;">
      <br /><br />
      <asp:Button ID="btnHODReplacementOK"     runat="server" Text="OK"     class="cssButton" OnClick="btnHODReplacementOK_Click" />
      <asp:Button ID="btnHODReplacementCancel" runat="server" Text="Cancel" class="cssButton" OnClick="btnHODReplacementCancel_Click" />
      
      
    </div>
    </ContentTemplate>
    <Triggers>
    <asp:AsyncPostBackTrigger ControlID="btnRefreshHODList" />
    </Triggers>
  </asp:UpdatePanel>
    </asp:Panel>
  
  <!-- Employee ReportingTo and HOD replacement confirmation -->
  <asp:Button runat="server" ID="btnRefreshReplacementList" style="display: none" />
  <asp:Button runat="server" ID="btnEmployeeReplacementPopupHidden" style="display: none" />
  <ajaxtoolkit:ModalPopupExtender    ID="mpeEmployeeReplacement"  runat="server" TargetControlID="btnEmployeeReplacementPopupHidden" PopupControlID="pnlEmployeeReplacement" CancelControlID="btnEmployeeReplacementCancel" BackgroundCssClass="cssPopupModalBackground" />

  <asp:Panel ID="pnlEmployeeReplacement" runat="server" CssClass="cssModalPopup" Style="display: none">
  <asp:UpdatePanel ID="udpEmployeeReplacement" runat="server" updatemode="Conditional">
  <ContentTemplate>
     <table style="width:100%; text-align:left">
    <tr>
      <td style="width:50px"><asp:Image runat="server" ID="imgEmployeeReplacement" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
      <td><asp:Label runat="server" ID="lblEmployeeReplacementTitle" Text="Confirmation"/></td>
    </tr>
    </table>
    .............................................................................................................................
    <br /><br />
     <asp:Panel ID="pnlEmployeeHODReplacement" runat="server">
    <center>
    <table>
    <tr><td style="width:300px">
    <asp:Literal runat="server" ID="litEmployeeHODInfo"         Text="Head of Department (Replacement) :"/>
    </td>
    <td>
    <asp:DropDownList ID="lstEmployeeHODReplacement" runat="server" DataSourceID="dtsEmployeeHODList"  DataTextField="User_Name" DataValueField="User_ID" Width="204px" class="cssDropdown" OnDataBound="lstEmployeeHODReplacement_DropDownCode_DataBound"  >
    </asp:DropDownList>
    </td>
    </tr>
    </table>
    </center>
    
    </asp:Panel>
     <asp:Panel ID="pnlEmployeeReportingToReplacement" runat="server">
    <center>
    <table>
     <tr><td style="width:300px">
    <asp:Literal runat="server" ID="litEmployeeReportingToInfo" Text="Reporting To (Replacement)       :"/>
    </td>
    <td>
    <asp:DropDownList ID="lstEmployeeReportingToReplacement" runat="server" DataSourceID="dtsRequesterList"  DataTextField="User_Name" DataValueField="User_ID" Width="204px" class="cssDropdown" OnDataBound="lstEmployeeReportingToReplacement_DropDownCode_DataBound"  >
    </asp:DropDownList>
    </td>
    </tr>
    </table>
    </center>
    
    </asp:Panel>
    <center>
<%--          <asp:RequiredFieldValidator ID="rfvHODReplacement" runat="server" ControlToValidate="lstHODReplacement" ErrorMessage="Please select Head of Department fot the replacement" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceHODReplacement" runat="Server" TargetControlID="rfvHODReplacement" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
--%>          
         </center>
    <div style="text-align: center;">
      <br /><br />
      <asp:Button ID="btnEmployeeReplacementOK"     runat="server" Text="OK"     class="cssButton" OnClick="btnEmployeeReplacementOK_Click" />
      <asp:Button ID="btnEmployeeReplacementCancel" runat="server" Text="Cancel" class="cssButton" OnClick="btnEmployeeReplacementCancel_Click" />
      
      
    </div>
    </ContentTemplate>
    <Triggers>
    <asp:AsyncPostBackTrigger ControlID="btnRefreshReplacementList" />
    </Triggers>
  </asp:UpdatePanel>
  
  </asp:Panel>
          
          
  <%-- animation --%>
  <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="udpSystemAccess">
  <Animations>
    <OnUpdating>
      <Sequence><HideAction AnimationTarget="imgSpinner" visible="true" /><Parallel Duration="0.1"><FadeOut MinimumOpacity=".5" /></Parallel></Sequence>
    </OnUpdating>
    <OnUpdated>
      <Sequence><Parallel Duration="0.1"><FadeIn MinimumOpacity=".5" /></Parallel><HideAction AnimationTarget="imgSpinner" /></Sequence>
    </OnUpdated>
  </Animations>                
  </ajaxToolkit:UpdatePanelAnimationExtender>
  
  <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender2" runat="server" TargetControlID="udpSystemAccessGrid">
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

