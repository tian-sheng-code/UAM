//Set the value of the textbox and hiddenfields in the parent page (the page that calls the popup)
function setParentWindowValue(rStrCode, rStrDescription, rStrEmail, rStrEmployeeID) {

  window.opener.document.getElementById(getQueryString('t')).value = rStrCode;
  window.opener.document.getElementById(getQueryString('c')).value = rStrEmployeeID;
  window.opener.document.getElementById(getQueryString('d')).value = rStrDescription;
  window.opener.document.getElementById(getQueryString('e')).value = rStrEmail;


      //Perform a post back in the parent page
  if (getQueryString('p') == 'True')
  {
    window.opener.__doPostBack(getQueryString('t'),'');
    //window.opener.__doPostBack('','');
  }
  //Close the popup window
  window.close();
}

//Function to retrieve the value of a query string variable
function getQueryString(queryStringID) {
  //Get the entire string of the query strings in the url, and cast them into an array
  str = window.location.search.substring(1);
  arr = str.split("&");

  //Loop the array to read the query strings
  for (i = 0; i < arr.length; i++) {
    qs = arr[i].split("=");

    //Compare the query string names
    if (qs[0] == queryStringID) {
      //Return the value
      return qs[1];
    }
  }
}

// Refresh back parent window
function refreshParent() {
  window.opener.location.href = window.opener.location.href;

  if (window.opener.progressWindow) {
    window.opener.progressWindow.close()
  }
  window.close();
}