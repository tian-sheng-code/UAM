<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="Card.ascx.vb" Inherits=".Card" %>

<style>
    .label-input,#lblDateValue{
            height: 25px;
        border: 1px solid #cbd1d7;
        border-radius: 3px;
        background: white;
        padding: 4px 10px;
    }
</style>

<div class="col-sm-6" style="padding-bottom: 5px;">
     <asp:label ID="lblCard" runat="server" Text="Access Card" class="form-label"/>
  
    <asp:label ID="lblCardValue" runat="server" mode="view" Style="display:block;" CssClass="label-input card-label"/>
    <div class="ui-widget">
    <asp:TextBox ID="txtCard" runat="server"  MaxLength="20" class="form-control input cssTextBox" mode="edit" style="width:100%" />
    </div>
    <asp:HiddenField ID="txtKeyID" runat="server" /> 
    <asp:CustomValidator ID="cvCard" runat="server" ErrorMessage="Please enter valid card" OnServerValidate="cvCard_OnServerValidate" Display="None" ControlToValidate="txtCard" SetFocusOnError="true" />
    <ajaxToolkit:ValidatorCalloutExtender ID="vceCard" runat="Server" TargetControlID="cvCard" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
   
 </div>

<div id="cdDateRow" runat="server" class="col-sm-6" style="padding-bottom: 5px;">

 
  <asp:label ID="lblDate" runat="server" Text="Handover Date" class="form-label"/>
    <asp:label ID="lblDateValue" runat="server" mode="view" Style="display:block;height: 25px;
        border: 1px solid #cbd1d7;
        border-radius: 3px;
        padding:4px 10px;
        background: white;"/>
    <asp:TextBox ID="txtDate" runat="server" mode="edit"  class="form-control input datetimepicker cssTextBox" autocomplete="off" />
    <%-- Card Date Validation --%>          
    <ajaxToolkit:CalendarExtender ID="cexCard" runat="server" PopupButtonID="imgCard" TargetControlID="txtDate" CssClass="cssCal"/>
    <asp:Image ID="imgCard" ImageUrl="~/images/calendar/calendar.jpg" runat="server" mode="edit" Style="display:none;" />           
    <asp:CustomValidator ID="cvDate" runat="server" ErrorMessage="Please enter valid Date in dd/mmm/yyyy format"  OnServerValidate="cvDate_OnServerValidate" Display="None" ControlToValidate="txtDate" SetFocusOnError="true" />
    <ajaxToolkit:ValidatorCalloutExtender ID="vceDate" runat="Server" TargetControlID="cvDate" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />             
 
 </div>
