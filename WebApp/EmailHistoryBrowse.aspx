<%@ Page Title="" Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeFile="EmailHistoryBrowse.aspx.vb" Inherits="EmailHistoryBrowse"  ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" Runat="Server">

 <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select History --%>


  <asp:ObjectDataSource ID="dtsHistorys" runat="server" TypeName="EmailManager" SelectMethod="GetEmailHistoryList" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:ControlParameter ControlID="lstSearchTransType"  Name="rStrTransType"    Type="String" PropertyName="Text" />
      <asp:ControlParameter ControlID="txtSearchTransSysNo"   Name="rStrTransNo"          Type="String" />
      <asp:ControlParameter ControlID="txtSearchEmailSubject" Name="rStrEmailSubject"        Type="String" />
      <asp:ControlParameter ControlID="txtSearchDateFrom"     Name="rStrDateFrom"       Type="String" />
      <asp:ControlParameter ControlID="txtSearchDateTo"       Name="rStrDateTo"         Type="String" />
       <asp:Parameter                                          Name="rObjMessage"        Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource> 


    <asp:ObjectDataSource ID="dtsTransTypeList" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSTRANSTYPE" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>


   <%-- buttons --%>
 <div class="buttons">

     <asp:Label ID="lblPageTitle" runat="server" Text="Browse" CssClass="cssScreenTitle"/>
     <asp:Button ID="btnPrint" runat="server" Text="Print"  OnClick="btnPrint_Click" class="cssButton" visible="false"/>
     
 </div>
 <br /><br /> 
  
  <%-- search --%>
      
   <asp:Panel ID="pnlSearch" runat="server" CssClass="cssSearchPanel" BorderWidth="1" >
    <div class="cssSearchPanelDiv" width="100%">
      <table  class ="cssSearchPanelTitle">
      <tr>
        <td><asp:Label runat="server" ID="lblSearchPanel" Text="Search Panel" Font-Bold="true"/></td>
        <td></td>
        <td><asp:Image ID="imgSpinner" runat="server" ImageUrl="~/Images/spinner.gif" style="display:none" /></td>
      </tr>
      </table>               

      <table style="margin-top:10px" width="100%">
        <tr>
          <td style="width:150px"><asp:Label ID="lblSearchTransType" runat="server" Text="Transaction Type"/></td>
          <td style="width:300px">
            <asp:DropDownList ID="lstSearchTransType" runat="server" Width="300px" class="cssDropdown"   DataSourceID="dtsTransTypeList" DataValueField="Code" DataTextField="Description" OnDataBound="lstSearchTransType_DataBound">
            </asp:DropDownList>
          </td>
          <td style="width:30px">&nbsp;</td>
          <td style="width:150px"><asp:Label ID="lblSearchTransSysNo" runat="server" Text="Ref No"/></td>
          <td style="width:300px"><asp:TextBox ID="txtSearchTransSysNo" CssClass="cssTextBox" runat="server" Width="300px" MaxLength="60" /></td>
          <td style="width:30px">&nbsp;</td>
          <td></td>
          <td style="width:10px"> </td>
        </tr>
        <tr>
          <td style="width:150px"><asp:Label ID="lblSearchEmailSubject" runat="server" Text="Email Subject"/></td>
          <td style="width:300px"><asp:TextBox ID="txtSearchEmailSubject" CssClass="cssTextBox" runat="server" Width="300px" MaxLength="60" /></td>
          <td style="width:30px">&nbsp;</td>
          <td style="width:150px"><asp:Label ID="lblSearchDateFrom" runat="server" Text="Date From"/></td>
          <td style="width:300px">
            <asp:TextBox ID="txtSearchDateFrom" runat="server" class="cssTextBox" Width="100px" MaxLength="80" />
          <ajaxToolkit:CalendarExtender ID="cexSearchDateFrom" runat="server" PopupButtonID="imgCalendarImageFrom"
            TargetControlID="txtSearchDateFrom" CssClass="cssCal" />
          <asp:Image ID="imgCalendarImageFrom" ImageUrl="~/images/calendar/calendar.jpg" runat="server" />
          <asp:CustomValidator ID="cvSearchDateFrom" runat="server" ErrorMessage="Invalid Date"  OnServerValidate="cvSearchDateFrom_OnServerValidate" Display= "None" ControlToValidate="txtSearchDateFrom"   />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceSearchDateFrom" runat="Server" TargetControlID="cvSearchDateFrom" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif"  />
          <asp:Label ID="lblSearchDateTo" runat="server" Text="to"/>
           <asp:TextBox ID="txtSearchDateTo" runat="server" class="cssTextBox" Width="100px" MaxLength="80" />
          <ajaxToolkit:CalendarExtender ID="cexSearchDateTo" runat="server" PopupButtonID="imgCalendarImageTo"
            TargetControlID="txtSearchDateTo" CssClass="cssCal" />
          <asp:Image ID="imgCalendarImageTo" ImageUrl="~/images/calendar/calendar.jpg" runat="server" />
          <asp:CustomValidator ID="cvSearchDateTo" runat="server" ErrorMessage="Invalid Date"  OnServerValidate="cvSearchDateTo_OnServerValidate" Display= "None" ControlToValidate="txtSearchDateTo"   />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceSearchDateTo" runat="Server" TargetControlID="cvSearchDateTo" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif"  />
        

          </td>
          <td style="width:30px">&nbsp;</td>
          <td><asp:Button ID="btnSearchHistory" runat="server" Text="Search"  OnClick="btnSearchHistory_Click" class="cssButton" /></td>
          <td style="width:10px"> </td>
        </tr>
      
      </table>    

    </div>
  </asp:Panel>
    <ajaxToolkit:CollapsiblePanelExtender ID="cpe" runat="Server"
    TargetControlID="pnlSearch"
    CollapsedSize="40"
    ExpandedSize="200"
    Collapsed="false" ScrollContents="false" 
    ExpandControlID="lblSearchPanel"
    CollapseControlID="lblSearchPanel"
    TextLabelID="lblSearchPanel"
    CollapsedText="Search Panel [+]"
    ExpandedText="Search Panel [-]" 
    ExpandDirection="Vertical" /> 
  <br />
 
  <%-- grid --%>
  <%--<asp:UpdatePanel ID="udpHistory" runat="server"> 
  <ContentTemplate> 
      --%>
    <UserDefined:CustomGridview id="gvwHistory" runat="server" 
                  DataSourceID="dtsHistorys" 
                  CellPadding="4"  
                  PagerSettings-Position="Top"                   
                  GridLines="Both" 
                  AllowPaging="True" 
                  PageSize="10"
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
        <asp:BoundField DataField="Email_LogSysNo" HeaderText="Email Log Sys No" SortExpression=""      HeaderStyle-HorizontalAlign="Left" ItemStyle-Wrap="false"/> 
        <asp:BoundField DataField="Email_Subject" HeaderText="Email Subject" SortExpression="Email_Subject"      HeaderStyle-HorizontalAlign="Left"/> 
        <asp:BoundField DataField="Trans_Type" HeaderText="Trans Type" SortExpression="Trans_Type"      HeaderStyle-HorizontalAlign="Left" ItemStyle-Wrap="false"/> 
        <asp:BoundField DataField="Trans_SysNo" HeaderText="Ref No" SortExpression="Trans_SysNo"      HeaderStyle-HorizontalAlign="Left"/> 
        <asp:BoundField DataField="Email_Created" HeaderText="Email Created" SortExpression="Email_Created"      HeaderStyle-HorizontalAlign="Left" DataFormatString="{0:dd-MMM-yyyy}" ItemStyle-Wrap="false"/> 
        <asp:BoundField DataField="Email_Sent" HeaderText="Email Sent" SortExpression=""      HeaderStyle-HorizontalAlign="Left" DataFormatString="{0:dd-MMM-yyyy}" ItemStyle-Wrap="false"/> 
             
        <asp:TemplateField ItemStyle-Wrap="false">
          <ItemTemplate>
            <asp:HiddenField runat="server" ID="txtEmailContent" Value='<%# Bind("Email_Content")%>' />
            <asp:Button CausesValidation="false" runat="server" CssClass="cssButton" ID="btnView" CommandArgument='<%# Bind("Email_LogSysNo") %>' Text="Form" OnClick="btnView_Click"></asp:Button>
          </ItemTemplate>
        </asp:TemplateField>
      </Columns>  
    </UserDefined:CustomGridview>
    <%--
  </ContentTemplate>
  <Triggers>
    <asp:AsyncPostBackTrigger ControlID="btnSearchHistory" EventName="Click" />
  </Triggers>
  </asp:UpdatePanel>              

  <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="udpHistory">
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
</asp:Content>
