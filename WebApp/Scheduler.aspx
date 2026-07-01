<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Scheduler.aspx.vb" Inherits="Scheduler" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
         <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />
         <div>   
            <asp:label ID="lblDate" runat="server" Text="Date"/>  
            <asp:TextBox ID="txtDate" runat="server" Width="90px" MaxLength="11" text='' class="cssTextBox" OnTextChanged="txtTransferDate_OnTextChanged"   /> 
            <ajaxToolkit:CalendarExtender ID="cexDate" runat="server" PopupButtonID="imgCalDate" TargetControlID="txtDate" CssClass="cssCal"/>
            <asp:Image ID="imgCalDate" ImageUrl="~/images/calendar/calendar.jpg" runat="server"/>           
            <asp:Button ID="btnStart" runat="server" Text="Start" />       
      </div>
        
    
    <div>  </div>
    </form>
</body>
</html>
