<%@ Page Language="VB" AutoEventWireup="false" CodeBehind="Login.aspx.vb" Inherits="Login" ValidateRequest="false" %>

<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup" TagPrefix="UserDefined" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">

<head runat="server">
    <title>System Name</title>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1, shrink-to-fit=no">

    <link href="~/css/Fontcss.css" rel="stylesheet" type="text/css" />
    <link href="~/css/font-awesome.min.css" rel="stylesheet" type="text/css" />
    <link href="~/css/style_login.css" rel="stylesheet" type="text/css" />

    <style>
        .ftco-section {
            padding: 2em 0;
        }

.pt-5, .py-5 {
    padding-top: 1.2rem !important;
}

        .heading-section {
            font-size: 30px;
            color: #e67b7b;
            font-weight: bold;
            font-family: inherit;
        }

        .custom-select-group .fa {
            position: absolute;
            pointer-events: none;
            top: 15px;
            right: 15px;
            color: #fff;
        }

        .custom-select {
            -webkit-appearance: none;
            -moz-appearance: none;
            -o-appearance: none;
            appearance: none;
        }

        .cssModalPopup {
            padding: 15px !important;
            border-radius: 15px !important;
            border: solid 1px #ffffff21;
            background-color: #2e231cf0 !important;
        }

            .cssModalPopup input[type=submit] {
                cursor: pointer;
                border-radius: 40px;
                -webkit-box-shadow: none !important;
                box-shadow: none !important;
                font-size: 15px;
                text-transform: uppercase;
                min-width: 60px;
                outline: none;
                border: none;
                background: rgba(0,0,0, 0.45);
                color: white;
            }


        .custom-cssTextBoxError .ajax__validatorcallout_error_message_cell,
        .custom-cssTextBoxError .ajax__validatorcallout_icon_cell,
        .custom-cssTextBoxError .ajax__validatorcallout_close_button_cell {
            border: solid 1px #ffffff21;
            background-color: #ebbbbb;
            border-bottom: none;
            color: #403131;
        }

        .custom-cssTextBoxError .ajax__validatorcallout_icon_cell {
            position: relative;
            min-width: 35px;
        }

            .custom-cssTextBoxError .ajax__validatorcallout_icon_cell img {
                width: 80%;
                position: absolute;
                top: 50%;
                left: 50%;
                transform: translate(-50%, -50%);
            }

        .custom-cssTextBoxError .ajax__validatorcallout_close_button_cell {
            position: relative;
            min-width: 35px;
        }

            .custom-cssTextBoxError .ajax__validatorcallout_close_button_cell .ajax__validatorcallout_innerdiv {
                width: 80%;
                position: absolute;
                top: 12px;
                left: 70%;
                transform: translate(-50%, -50%);
            }

                .custom-cssTextBoxError .ajax__validatorcallout_close_button_cell .ajax__validatorcallout_innerdiv img {
                    width: 12px;
                }

               
               #btnLogin{
                    width:150px;
               }

                #btnDisable.loading{
                    background: #575f59 !important;
                    border:none !important;
                    cursor:default !important;
                    width:150px;
                }
                
 .dot1, .dot2, .dot3 {
  background: #bbb7b7;
  width: 4px;
  height: 4px;
   border:double;
   border-color:#bbb7b7;
  border-radius: 50%;
  margin: 10px;
}

.dot1 {
  animation: jump 1.6s -0.32s linear infinite;
  background: #bbb7b7;
}
.dot2 {
    animation: jump 1.6s -0.16s linear infinite;
    background: #bbb7b7;
}
.dot3 {
    animation: jump 1.6s linear infinite;
    background: #bbb7b7;
}

@keyframes jump {
  0%, 80%, 100% { 
    -webkit-transform: scale(0);
    transform: scale(0);
  } 40% { 
    -webkit-transform: scale(2.0);
    transform: scale(2.0);
  }
}




.login {
  min-height: 100vh;
}

/*.bg-image {
  background-image: url(images/maxresdefault2.png);
  background-size: cover;
  background-position: center;
}*/

.bg-image {
    background-image: url(images/login1.png);
    background-size: cover;
}

.login-heading {
  font-weight: bold;
    font-size: 22px;
    color: #4b6c51;
      -webkit-text-stroke: 1px;
  text-stroke: 1px;
}
.cssLoginVersion{
    float: right;
    font-size: 12px;
    color: #4b6c51;
    margin-right: 15px;
}

.btn-login {
  font-size: 0.9rem;
  letter-spacing: 0.05rem;
  padding: 0.75rem 1rem;
  width:100%;
}
.form-floating{
    position:relative;
}

.form-floating .ajax__validatorcallout_popup_table{
    position: absolute !important;
    left: 220px !important;
    top: -40px !important;
}

body:after {
    opacity: .58;
}

.container {
  width: 100%;
  padding-right: 15px;
  padding-left: 15px;
  margin-right: auto;
  margin-left: auto; }
  @media (min-width: 576px) {
    .container {
      max-width: 540px; } }
  @media (min-width: 768px) {
    .container {
      max-width: 720px; } }
  @media (min-width: 992px) {
    .container {
      max-width: 640px; } }
  @media (min-width: 1200px) {
    .container {
      max-width: 640px; } }

  body:after {
    background: #fdfdfd;
}

  .form-control:hover, .form-control:focus {
    background: #4b6c5170;
    }

  .form-control {
    background: #4b6c512e;
    color: #4B6C53 !important;
}

  input:-webkit-autofill,
input:-webkit-autofill:hover, 
input:-webkit-autofill:focus, 
input:-webkit-autofill:active{
    -webkit-background-clip: text;
    -webkit-text-fill-color: #4B6C53;
    transition: background-color 5000s ease-in-out 0s;
    box-shadow: inset 0 0 30px 30px #4b6c5170;
}


 .form-control::placeholder { /* Chrome, Firefox, Opera, Safari 10.1+ */
  color: #4b6c51a8 !important;
  opacity: 1; /* Firefox */
}

  .btn.btn-primary {
    background: #4b6c51 !important;
    border: 1px solid #4b6c51 !important;
    color: #fff !important;
}

  a {
    color: #4b6c51;
}

  .field-icon {
    color: #4b6c51a8;
}
    </style>

</head>



<body>

<div class="container-fluid ps-md-0">
  <div class="row g-0">
 <div class="d-none d-md-flex col-md-4 col-lg-4 bg-image">
        <img src="Images/logo/Musim_Mas_Logo_Green.png" alt="..." height="36" 
            style="position: absolute;
            width: 100px;
            height: 80px;right: 20px;top: 10px;opacity: 0.8;">
<%--         <p style="
        position: absolute;
        right: 10px;
        font-size: 13px;
        color: white;
        top: 90px;
        text-align: center;
        line-height: 18px;
        text-shadow: #362e10 1px 2px 3px;">A Member of <br>Musim Mas Group</p>--%>
    </div>
    <div class="col-md-8 col-lg-8">
      <div class="login d-flex align-items-center py-5">
        <div class="container">
          <div class="row">
            <div class="col-md-9 col-lg-8 mx-auto" style="padding:0;">

               <img src="Images/logo/logo_app2.png" alt="..." height="36" style="position: absolute;width: 50px;height: 50px;border-radius: 25px;box-shadow: -4px 6px 9px #949a96;">
      <div style="margin-left:60px;">
                         <asp:Label runat="server" ID="lblLoginTitle" class="login-heading mb-4" Text="User Access Management" />
      </div>

               <asp:Label runat="server" ID="lblLoginVersion" class="cssLoginVersion" Text="Version x.x" />


              <!-- Sign In Form -->
              <form id="frmLogin" runat="server" >
                       <ajaxToolkit:ToolkitScriptManager runat="server" />
                       <asp:HiddenField ID="csrfToken" runat="server" />
                <div class="form-floating mb-3">
                  <asp:TextBox ID="txtUserID" runat="server" class="form-control" MaxLength="12" placeholder="Username" EnableViewState="true" />
                  <asp:RequiredFieldValidator ID="rfvUserID" runat="server" ControlToValidate="txtUserID" ErrorMessage="Please enter User ID" Display="None" />
                  <ajaxToolkit:ValidatorCalloutExtender ID="vceUserID"  runat="Server" TargetControlID="rfvUserID" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />              
             
                </div>
                <div class="form-floating mb-3">
                  <asp:TextBox ID="txtPassword" TextMode="Password" runat="server" class="form-control" placeholder="Password" EnableViewState="true" />
                  <span toggle="#password-field" class="fa fa-fw fa-eye field-icon toggle-password"></span>
                  <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword" ErrorMessage="Please enter Password" Display="None" />
                  <ajaxToolkit:ValidatorCalloutExtender ID="vcePassword"  runat="Server" TargetControlID="rfvPassword" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
          
             
                </div>
                <div class="form-floating mb-3">
                  <asp:TextBox ID="txtVIPAccess" runat="server" class="form-control" MaxLength="6" placeholder="VIP Access Code" />
                  
                </div>

                       <div class="form-group custom-select-group" style="display: none;">


                                        <asp:DropDownList ID="lstLanguage" runat="server" class="form-control custom-select" placeholder="Language" EnableViewState="true">
                                        </asp:DropDownList>
                                        <i class="fa fa-chevron-down"></i>
                                    </div>

                <div class="d-grid" style="text-align:center;">
                 <asp:Button ID="btnLogin" runat="server" Text="Login" class="btn btn-lg btn-primary btn-login text-uppercase fw-bold mb-2" onclientclick="login_click('show')"  />
                                        <asp:Label ID="btnDisable" runat="server" class="btn btn-lg btn-primary btn-login text-uppercase fw-bold mb-2 loading" style="display:none;" >
                                         <div style="margin: 0;
                                                                  padding-top: 5px;
                                                                  display: flex;
                                                                  flex-direction: row;
                                                                  align-items: center;
                                                                  justify-content: center;">
                                            <div class="dot1"></div>
                                            <div class="dot2"></div>
                                            <div class="dot3"></div>
                                             </div>
                                        </asp:Label>

                    <div class="text-center">
                        <asp:LinkButton ID="lnkForgotPassword" runat="server" Text="Forgot Password" CausesValidation="false" class="small" />
                  </div>
                          <UserDefined:ShowPopup ID="popShowPopup" runat="server" />
                </div>

              </form>

<div style="text-align: justify;line-height: 1.2em;font-size: 13px;margin-top: 16px;">
    <span>I acknowledge that in the course of my work, I may be in possession of or have access to digital assets in any form, such as data, digital records, and system configurations, which are important parts of Musim Mas Group’s assets. The integrity of these digital assets are important for the smooth functioning of the Musim Mas Group’s business operations and I undertake to protect and uphold the integrity of the Musim Mas Group's digital assets during the course of my employment.</span>
</div>

            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</div>


    <%--<section class="ftco-section">
        <div class="container">

            <div class="row justify-content-center">
                <div class="col-md-6 text-center mb-5">
                    <asp:Label runat="server" ID="lblLoginTitle" class="heading-section" Text="User Access Management" /><br />
                    <asp:Label runat="server" ID="lblLoginVersion" class="cssLoginVersion" Text="Version x.x" />
                </div>
            </div>

            <div class="row justify-content-center">
                <div class="col-md-6 col-lg-4">
                    <div class="login-wrap p-0">
                        <form id="frmLogin" runat="server" class="signin-form">

                    
                                    <ajaxToolkit:ToolkitScriptManager runat="server" />

                                    <div class="form-group">

                                        <asp:TextBox ID="txtUserID" runat="server" class="form-control" MaxLength="12" placeholder="Username" EnableViewState="true" />
                                        <asp:RequiredFieldValidator ID="rfvUserID" runat="server" ControlToValidate="txtUserID" ErrorMessage="Please enter User ID" Display="None" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceUserID" runat="Server" TargetControlID="rfvUserID" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />

                                    </div>
                                    <div class="form-group">

                                        <asp:TextBox ID="txtPassword" TextMode="Password" runat="server" class="form-control" placeholder="Password" EnableViewState="true" />
                                        <span toggle="#password-field" class="fa fa-fw fa-eye field-icon toggle-password"></span>
                                        <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword" ErrorMessage="Please enter Password" Display="None" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vcePassword" runat="Server" TargetControlID="rfvPassword" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />

                                    </div>
                                    <div class="form-group">
                                        <asp:TextBox ID="txtVIPAccess" runat="server" class="form-control" MaxLength="6" placeholder="VIP Access Code" />
                                    </div>
                                    <div class="form-group custom-select-group" style="display: none;">


                                        <asp:DropDownList ID="lstLanguage" runat="server" class="form-control custom-select" placeholder="Language" EnableViewState="true">
                                        </asp:DropDownList>
                                        <i class="fa fa-chevron-down"></i>
                                    </div>

                                    <div class="form-group">
                                        <asp:Button ID="btnLogin" runat="server" Text="Login" class="form-control btn btn-primary submit px-3" onclientclick="login_click('show')"  />
                                        <asp:Label ID="btnDisable" runat="server" class="form-control btn btn-primary submit px-3 loading" style="display:none;" >
                                         <div style="margin: 0;
                                                                  padding-top: 5px;
                                                                  display: flex;
                                                                  flex-direction: row;
                                                                  align-items: center;
                                                                  justify-content: center;">
                                            <div class="dot1"></div>
                                            <div class="dot2"></div>
                                            <div class="dot3"></div>
                                             </div>
                                        </asp:Label>
                                    
                                    </div>

                                    <div class="form-group d-md-flex">
                                        <div class="w-50">
                                        </div>
                                        <div class="w-50 text-md-right">
                                            <asp:LinkButton ID="lnkForgotPassword" runat="server" Text="Forgot Password" CausesValidation="false" Style="color: #fff" />
                                        </div>
                                    </div>



                                
                                    <UserDefined:ShowPopup ID="popShowPopup" runat="server" />
                          
                        </form>
                    </div>
                </div>
            </div>

        </div>





    </section>--%>



    <script type="text/javascript" src="js/jquery-3.3.1.min.js"></script>
    <!-- Popper.JS -->
    <script type="text/javascript" src="js/popper.min.js"></script>
    <!-- Bootstrap JS -->
    <script type="text/javascript" src="js/bootstrap.min.js"></script>
    <!-- jQuery Custom Scroller CDN -->
    <script type="text/javascript" src="js/main.js"></script>


    <script type="text/javascript">

        //var originalValidationFunction = Page_ClientValidate;
        //if (originalValidationFunction && typeof (originalValidationFunction) == "function") {
        //    Page_ClientValidate = function (validationGroup) {
        //        originalValidationFunction(validationGroup);

        //        if (!Page_IsValid) {
        //            // your code here
        //            alert("oops!");
        //        }
        //    };
        //}


        function login_click(p) {

            var isValid = Page_ClientValidate();
            if (isValid) {
                if (p == "show") {
                    $("#btnDisable").show();
                    $("#btnLogin").hide();
                } else {
                    $("#btnDisable").hide();
                    $("#btnLogin").show();
                }
            }

        }



    </script>
</body>

</html>
