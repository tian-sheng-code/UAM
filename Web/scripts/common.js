//to check if text is valid date with dd-mmm-yyyy format
function IsValidDate(mydate) {
  mydate = mydate.toLowerCase();
  var filter = /^([012]?\d|3[01])-(jan|feb|mar|apr|may|jun|jul|aug|sep|oct|nov|dec)-\d\d\d\d/
  var OK = filter.test(mydate);
  if (!OK) return false;
  var dateArr = mydate.split("-");
  var Day = dateArr[0], Month = dateArr[1], Year = dateArr[2];
  var LeapYear = (((Year % 4) == 0) && ((Year % 100) != 0) || ((Year % 400) == 0));
  if (Month == "feb") OK = LeapYear ? Day <= 29 : Day <= 28;
  else if ((Month == "apr") || (Month == "jun") || (Month == "sep") || (Month == "nov")) OK = (Day > 0 && Day <= 30);
  else OK = (Day > 0 && Day <= 31);
  if (Year > 9999 || Year < 1753) OK = false;
  return OK
}

//to convert dd-mmm-yyyy string to javascript date object
function GetDate(mydate) {
  var dateArr = mydate.toLowerCase().split("-");
  var Day = dateArr[0];
  var Month = "jan|feb|mar|apr|may|jun|jul|aug|sep|oct|nov|dec".indexOf(dateArr[1]) / 4;
  var Year = dateArr[2];
  return new Date(Year, Month, Day, 0, 0, 0, 0);
}

//to compare 2 dates
function CompareDate(dt1, dt2) {
  if (!IsValidDate(dt1) || !IsValidDate(dt2)) return 0;
  dt1 = GetDate(dt1);
  dt2 = GetDate(dt2);
  if (dt1 < dt2) return -1;
  if (dt1.getTime() == dt2.getTime()) return 0;
  if (dt1 > dt2) return 1;
}

//this can be used for custom client validation function
function ValidateDate(sender, args) {
  var txt = document.getElementById(sender.controltovalidate);
  args.IsValid = IsValidDate(txt.value);
}

//this to prevent submitting large data in textarea
if(document.forms.length > 0){
  document.forms[0].onsubmit = function() {
    var objs = document.getElementsByTagName("TEXTAREA");
    for (var i = 0; i < objs.length; i++) {
      if (objs[i].value.length > 4000) objs[i].value = objs[i].value.substr(0, 4000);
    }
  };
};

function printElement(elem, data) {
    var $title = $(".cssPageTitle,.cssScreenTitle");
    var title = "";
    if ($title.length > 0) title = "<h1>" + $title[0].innerHTML + "</h1>";

    if (data == undefined) data = $("#" + elem).html();

    data = data.replace(/<script\b[^<]*(?:(?!<\/script>)<[^<]*)*<\/script>/gi, "").replace("<a", "<x").replace("</a>", "</x>");
    var mywindow = window.open('_blank', 'print', 'height=400,width=600,left=10000');
    mywindow.document.write('<html><head><title></title>')
    mywindow.document.write('<style>body tr td {font-family:arial; font-size: 9pt;} .label {font-weight:bold;} .hidden {display:none;} .header {padding-top: 10px; font-weight:bold; font-size: 12pt; display: block;} tr {vertical-align: top;} select, input, textarea {border: none;} .labelvalue {display: block; padding-left: 10px;}</style>');
    mywindow.document.write('</head><body >');
    mywindow.document.write(title);
    mywindow.document.write(data);
    mywindow.document.write('</body></html>');
    mywindow.window.location.reload();
    mywindow.focus();
    mywindow.print();
    mywindow.close();
    return true;
}

$(function () {
  $("input[class*='cssTextBoxAutoComplete']").autocomplete({
    source: function (request, response) {
      var itemSource = $('#' + this.element.attr('id')).data("item-source");
      var results = $.ui.autocomplete.filter(itemSource, request.term);
      response(results.slice(0, 10));
    },    
    change: function (event, ui) {
      if (!ui.item) {
        //check unkown item
        var ctrlid = $(this).data("ctrl-id");
        var txtid = $("[id$=" + ctrlid + "]").attr("id");
        $("#" + txtid).val(''); //clear value
        $(this).val('');        //clear label
      }
    },
    focus: function (event, ui) {
      $(this).val(ui.item.label);
      return false;
    },
    select: function (event, ui) {
      $(this).val(ui.item.label);
      var ctrlid= $(this).data("ctrl-id");
      var txtid = $("[id$=" + ctrlid + "]").attr("id");     
      $("#" + txtid).val(ui.item.value); 
      return false;
    }
  });
});
