<%@ Page Title="" Language="VB" MasterPageFile="~/PopupMasterPage.master" AutoEventWireup="false" CodeBehind="ItemAttachmentPopup.aspx.vb" Inherits=".ItemAttachmentPopupPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" Runat="Server"> 
   
    <div style="width:99%;" runat="server" id="divContent">
    <div style="top:0px;" class="buttons">
      <asp:Button ID="btnSave" runat="server" Text="Save" OnClick="btnSave_Click" CssClass ="cssButton" />
      <asp:Button ID="btnCancel" runat="server" class="cancel" Text ="Cancel" OnClientClick="window.parent.closeDialog(); return false;" UseSubmitBehavior="false" CssClass ="cssButton" visible="false"/>      
    </div>
        <br />
        <br />
    <table> 
      <tr valign="top">
        <td><asp:Label ID="lblFile" runat="server" Text="File" AssociatedControlID="fileUpload"/></td>
        <td> 
          <div runat="server" id="divUpload">
            <asp:FileUpload runat="server" ID="fileUpload" required="true" title="Please select a valid file" Width="400" mode="edit" checkfile="true"/>
          </div>
        </td>
      </tr> 
    </table>
   
  </div>
    
</asp:Content>
  