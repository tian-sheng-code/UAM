<%@ Page Language="VB" AutoEventWireup="false" CodeBehind="Scheduler.aspx.vb" Inherits="Scheduler" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
         <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />
         <div id="divSchedule" > 
           <asp:Panel ID="pnlSchedule" runat="server" GroupingText="Test Exit Reminder Email, Transfer Department" Width="600px">
            <asp:label ID="lblDate" runat="server" Text="Date"/>  
            <asp:TextBox ID="txtDate" runat="server" Width="90px" MaxLength="11" text='' class="cssTextBox datetimepicker" OnTextChanged="txtTransferDate_OnTextChanged"   /> 
            <ajaxToolkit:CalendarExtender ID="cexDate" runat="server" PopupButtonID="imgCalDate" TargetControlID="txtDate" CssClass="cssCal"/>
            <asp:Image ID="imgCalDate" ImageUrl="~/images/calendar/calendar.jpg" runat="server"/>          
            <asp:TextBox ID="txtEffectiveTime" runat="server" Width="90px" MaxLength="11" text='' class="cssTextBox" />
            <ajaxToolkit:MaskedEditExtender ID="txtEffectiveTime_MaskedEditExtender" runat="server"
                Enabled="True" Mask="99:99" MaskType="Time" TargetControlID="txtEffectiveTime" UserTimeFormat="TwentyFourHour"
                CultureName="en-us" />
            <ajaxToolkit:MaskedEditValidator ID="txtEffectiveTime_MaskedEditValidator" runat="server"
              ControlExtender="txtEffectiveTime_MaskedEditExtender" ControlToValidate="txtEffectiveTime"
              ValidationGroup="MKE" Display="Dynamic" EmptyValueBlurredText="" EmptyValueMessage="Please enter a valid 24H. (HH:mm)"
              InvalidValueMessage="Invalid time entered." IsValidEmpty="true" TooltipMessage="Enter a valid 24H time. (HH:mm)" />
            <asp:Button ID="btnStart" runat="server" Text="Start" OnClick="btnStart_Click" />  
           </asp:Panel>     
         </div>
        <br />

         <div id="divReminder">
           <asp:Panel ID="pnlReminder" runat="server" GroupingText="Send outstanding requests reminder email" Width="600px">
             <asp:Button ID="btnReminder" runat="server" Text="Send Reminder" OnClick="btnReminder_Click" OnClientClick="this.enabled=false" /> 
             <asp:UpdatePanel ID="udpMessage" runat="server" >
               <ContentTemplate>
                 <asp:Literal ID="litMessage" runat="server"></asp:Literal>
               </ContentTemplate>
             </asp:UpdatePanel>
          </asp:Panel> 
         </div>
       <br />
       <div id="divScheduler2" > 
           <asp:Panel ID="Panel1" runat="server" GroupingText="Send Exit Clearance Reminder Email on Physical Last Date" Width="600px">
            <asp:label ID="Label1" runat="server" Text="Physical Last Date"/>  
            <asp:TextBox ID="txtPhysicalLastDate" runat="server" Width="90px" MaxLength="11" text='' class="cssTextBox datetimepicker" OnTextChanged="txtPhysicalLastDate_OnTextChanged"   /> 
            <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" PopupButtonID="imgCalDate2" TargetControlID="txtPhysicalLastDate" CssClass="cssCal"/>
            <asp:Image ID="imgCalDate2" ImageUrl="~/images/calendar/calendar.jpg" runat="server"/>                      
            <asp:Button ID="btnSendPhysicalLastDate" runat="server" Text="Send" OnClick="btnSendPhysicalLastDate_Click" />  
            <asp:UpdatePanel ID="UpdatePanel1" runat="server" >
               <ContentTemplate>
                 <asp:Literal ID="litMessage2" runat="server"></asp:Literal>
               </ContentTemplate>
             </asp:UpdatePanel>
           </asp:Panel>     
       </div>
       <br />
       <div id="divScheduler3" > 
           <asp:Panel ID="pnlAfter" runat="server" GroupingText="Send Exit Clearance Reminder Email After Physical Last Date" Width="600px">
            <asp:label ID="lblAfter" runat="server" Text="Date"/>  
            <asp:TextBox ID="txtAfter" runat="server" Width="90px" MaxLength="11" text='' class="cssTextBox datetimepicker" /> 
            <ajaxToolkit:CalendarExtender ID="CalendarExtender2" runat="server" PopupButtonID="imgCalAfter" TargetControlID="txtAfter" CssClass="cssCal"/>
            <asp:Image ID="imgCalAfter" ImageUrl="~/images/calendar/calendar.jpg" runat="server"/>                      
            <asp:Button ID="btnAfter" runat="server" Text="Send" OnClick="btnAfter_Click" />  
            <asp:UpdatePanel ID="updAfter" runat="server" >
               <ContentTemplate>
                 <asp:Literal ID="litAfter" runat="server"></asp:Literal>
               </ContentTemplate>
             </asp:UpdatePanel>
           </asp:Panel>     
         </div>

        <br />
        <div id="divScheduler4" runat="server"> 
            <asp:Panel ID="pnlDSSAgent" runat="server" GroupingText="DSS Agent" Width="1381px">
             <asp:label ID="lblQuery" runat="server" Text="Query"/>  
                <asp:TextBox ID="txtQuery" runat="server" Text='' Width="1031px" class="form-control input" Height="71px" />
                <br />
             <asp:label ID="lblConnection" runat="server" Text="Connection"/>  
     <asp:TextBox ID="txtConnection" runat="server" Text='' Width="975px" class="form-control input" />
                <br />
                             <asp:label ID="lblUrl" runat="server" Text="Url"/>  
     <asp:TextBox ID="txtUrl" runat="server" Text='' Width="1026px" class="form-control input" />
             <asp:Button ID="Button1" runat="server" Text="Send" OnClick="btnExecute_Click" />  
                <br /><br />   
                                        <asp:label ID="lblResult" runat="server" Text="Result"/>  
<asp:TextBox ID="txtResult" runat="server" Text='' Width="1297px" class="form-control input" Height="40px" style="margin-top: 0px; margin-bottom: 8px" />

             <asp:UpdatePanel ID="UpdatePanel2" runat="server" >
                <ContentTemplate>
                  <asp:Literal ID="litExecute" runat="server"></asp:Literal>
                </ContentTemplate>
              </asp:UpdatePanel>
            </asp:Panel>     
          </div>
          <%-- animation --%>
        <ajaxToolkit:UpdatePanelAnimationExtender runat="server" TargetControlID="udpMessage">
        <Animations>
          <OnUpdating>
            <Sequence><HideAction AnimationTarget="imgSpinner" visible="true" /><Parallel Duration="0.1"><FadeOut MinimumOpacity=".5" /></Parallel></Sequence>
          </OnUpdating>
          <OnUpdated>
            <Sequence><Parallel Duration="0.1"><FadeIn MinimumOpacity=".5" /></Parallel><HideAction AnimationTarget="imgSpinner" /></Sequence>
          </OnUpdated>
        </Animations>                
        </ajaxToolkit:UpdatePanelAnimationExtender>
    <div>  </div>
    </form>
</body>
</html>
