/*~~~~~~~~~~~~~~~ Sweet Alerts ~~~~~~~~~~~~~~~~*/
function errorAlert(title, text) {
    swal({
        title: title,
        text: text,
        confirmButtonColor: '#EF5350',
        type: 'error'
    });
}

function warningAlert(title, text) {
    swal({
        title: title,
        text: text,
        confirmButtonColor: '#2196F3',
        type: 'info'
    });
}

$('.delete-element').click(function () {
    var url = $(this).data('url');
    var title = $(this).data('title');
    var subtitle = $(this).data('subtitle');
    var answer = $(this).data('answer');
    swal({
        title: title,
        text: subtitle,
        type: "warning",
        showCancelButton: true,
        confirmButtonColor: "#DD6B55",
        confirmButtonText: answer,
        closeOnConfirm: false,
        showLoaderOnConfirm: true
    },
    function (isconfirm) {
        if (isconfirm) document.location.href = url;
    });
});
/*~~~~~~~~~~~~~~~ Sweet Alerts ~~~~~~~~~~~~~~~~*/

/*~~~~~~~~~~~~~~~ Dates Pickers ~~~~~~~~~~~~~~~~*/
function getDateTimeFormat(currentCultureName) {
    var format;

    switch (currentCultureName) {
        case "es":
            format = "DD/MM/YYYY HH:mm";
            break;
        case "pt":
            format = "DD/MM/YYYY HH:mm";
            break;
        case "en":
            format = "MM/DD/YYYY HH:mm";
          break;
        default:
            format = "DD/MM/YYYY HH:mm";
    }

    return format;
}

function getDateFormat(currentCultureName) {
    var format;

    switch (currentCultureName) {
        case "es":
            format = "DD/MM/YYYY";
            break;
        case "pt":
            format = "DD/MM/YYYY";
            break;
        case "en":
            format = "MM/DD/YYYY";
            break;
        default:
            format = "DD/MM/YYYY";
    }

    return format;
}

function loadDatePicker(currentCultureName) {
    $(".datepicker-init").datetimepicker({
        widgetPositioning: {
            horizontal: "left"
        },
        icons: {
            time: "fa fa-clock-o",
            date: "fa fa-calendar",
            up: "fa fa-arrow-up",
            down: "fa fa-arrow-down"
        },
        //locale: 'es',
        //language: "es-us",
        format: getDateTimeFormat(currentCultureName)
    });
}

function loadDateOnlyPicker(currentCultureName) {
    $(".datepicker-only-init").datetimepicker({
        widgetPositioning: {
            horizontal: 'left'
        },
        icons: {
            time: "fa fa-clock-o",
            date: "fa fa-calendar",
            up: "fa fa-arrow-up",
            down: "fa fa-arrow-down"
        },
        minDate: new Date(),
        //locale: 'es',
        defaultDate: new Date(),
        format: getDateFormat(currentCultureName)
    });
}

function loadDatePickerNoTime(currentCultureName) {
    $(".datepicker-init-notime").datetimepicker({
        widgetPositioning: {
            horizontal: "left"
        },
        format: getDateTimeFormat(currentCultureName)
    });
}
/*~~~~~~~~~~~~~~~ Dates Pickers ~~~~~~~~~~~~~~~~*/


/*~~~~~~~~~~~~~~~ Alerts Toastr ~~~~~~~~~~~~~~~~*/

function SuccessAlert(Title, Text) {
    toastr.options = {
        closeButton: true,
        positionClass: "toast-top-right",
        preventDuplicates: true,
        showDuration: "3000",
        hideDuration: "10000"
    };

    toastr.success(Text,Title);
}

/*~~~~~~~~~~~~~~~ Alerts Toastr ~~~~~~~~~~~~~~~~*/


/*~~~~~~~~~~~~~~~ Notifications Toastr ~~~~~~~~~~~~~~~~*/
function shoNotificationNewUnitFile(TName, Text, Where, Picture, Url) {
    toastr.options = {
        closeButton: true,
        positionClass: "toast-bottom-right",
        preventDuplicates: true,
        showDuration: "6000",
        hideDuration: "10000",
        onclick: function () { window.location.href = Url; }
    };

    toastr.info("<div class='text-notification'><strong>" + TName + " </strong>" + Text + "</div>" + "<small>" + Where + "</small>", "<img class='img-profile-rounded img-notification' src='" + Picture + "'/>");
}

function shoNotificationNewForum(TName, Text, Where, Picture, Url) {
    toastr.options = {
        closeButton: true,
        positionClass: "toast-bottom-right",
        preventDuplicates: true,
        showDuration: "6000",
        hideDuration: "10000",
        onclick: function () { window.location.href = Url; }
    };

    toastr.info("<div class='text-notification'><strong>" + TName + " </strong>" + Text + "</div>" + "<small>" + Where + "</small>", "<img class='img-profile-rounded img-notification' src='" + Picture + "'/>");
}

function shoNotificationMessageCh(Text, Title, Where, Picture, Url)
{
    toastr.options = {
        closeButton: true,
        positionClass: "toast-bottom-right",
        preventDuplicates: true,
        showDuration: "4000",
        hideDuration: "10000",
        onclick: function () { window.location.href = Url; }
    };

    toastr.info("<div class='text-notification'>" + Text + "</div>" + "<small>" + Where + "</small>", Title + "<img class='img-profile-rounded img-notification' src='" + Picture + "'/>");
}

function shoNotificationMessageGr(Text, Title, Where, Picture, Url) {
    toastr.options = {
        closeButton: true,
        positionClass: "toast-bottom-right",
        preventDuplicates: true,
        showDuration: "4000",
        hideDuration: "10000",
        //hideMethod: "fadeIn",
        onclick: function () { window.location.href = Url; }
    };

    toastr.info("<div class='text-notification'>" + Text + "</div>" + "<small>" + Where + "</small>", Title + "<img class='img-profile-rounded img-notification' src='" + Picture + "'/>");
}

function shoNotificationFileGr(Text, Title, Where, Picture, Url) {
    toastr.options = {
        closeButton: true,
        positionClass: "toast-bottom-right",
        preventDuplicates: true,
        showDuration: "6000",
        hideDuration: "10000",
        onclick: function () { window.location.href = Url; }
    };

    toastr.info("<div class='text-notification'><strong>" + Title + " </strong>" + Text + "</div>" + "<small>" + Where + "</small>", "<img class='img-profile-rounded img-notification' src='" + Picture + "'/>");
}
/*~~~~~~~~~~~~~~~ Notifications Toastr ~~~~~~~~~~~~~~~~*/


/*~~~~~~~~~~~~~~~ Loading Buttons ~~~~~~~~~~~~~~~~*/
$('#SubmittingForm').submit(function () {

    if ($('#SubmittingForm').valid()) {
        var elem = $('#SubmittingButton');
        var text = $('#SavingLabel').val();
        elem.html(text);
        elem.addClass('lr-button-submitting').removeClass('btn-def');
        elem.attr('disabled', true);
    } else {
        var elem = $('#SubmittingButton');
        elem.html("Guardar");
        elem.addClass('btn-def').removeClass('lr-button-submitting');
        elem.attr('disabled', false);
    }
    
    return true;
});
/*~~~~~~~~~~~~~~~ Loading Buttons ~~~~~~~~~~~~~~~~*/