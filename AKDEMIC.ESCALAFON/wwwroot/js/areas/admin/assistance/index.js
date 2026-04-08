var assistance = function () {
    var form = {
        formValidate : null,
        validate: function () {
            form.formValidate = $("#assistance").validate({
                submitHandler: function (formElement) {
                    form.submit(formElement);
                }
            });
        },
        submit: function (formElement) {
            var formData = new FormData($(formElement).get(0));
            $("#assistance input").attr("disabled", true);
            $("#btnSave").addLoader();
            $(".custom-file").append("<div id='space-bar' class='m--space-10'></div><div class='progress m-progress--sm'><div class='progress-bar progress-bar-striped progress-bar-animated m--bg-primary' role='progressbar'></div></div>");
            $(".progress-bar").width("0%");
            $.ajax({
                data: formData,
                type: "POST",
                contentType: false,
                processData: false,
                url: $(formElement).attr("action"),
                // this part is progress bar
                xhr: function () {
                    var xhr = new window.XMLHttpRequest();
                    xhr.upload.onprogress = function (evt) {
                        if (evt.lengthComputable) {
                            var percentComplete = evt.loaded / evt.total;
                            percentComplete = parseInt(percentComplete * 100);
                            $(".progress-bar").width(percentComplete + "%");
                        }
                    };
                    return xhr;
                }
            }).always(function () {
                $("#assistance input").attr("disabled", false);
                $("#btnSave").removeLoader();
                $(".progress").empty().remove();
                $("#space-bar").remove();
            })
                .done(function (result) {
                    $("#assistance").resetForm();
                    $("[name='formatType']").trigger("change");
                    $("#input-file").next().html('');
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                })
                .fail(function (e) {
                    console.log(e);
                    toastr.error(e.responseText, "Error al procesar.");
                    if (e.responseText !== null) $("#alert-text").html(e.responseText);
                    else $("#alert-text").html(_app.constants.toastr.message.error.task);
                    $("#m-form_alert").removeClass("m--hide").show();
                    mApp.scrollTop();
                });
        },
        init: function () {
            form.validate();
        }
    };

    var select2 = {
        formats: {
            load: function () {
                $("[name='formatType']").select2({
                    placeholder: "Seleccionar formato..",
                    minimumResultsForSearch: -1
                });
            },
            init: function () {
                this.load();
            }
        },
        init: function () {
            this.formats.init();
        }
    };

    var datepickers = {
        init: function () {
            $(".input-datepicker").datepicker({
                endDate: '+0d',
                clearBtn: false,
                orientation: "bottom",
                format: _app.constants.formats.datetimepicker
            });
        }
    };

    return {
        init: function () {
            select2.init();
            form.init();
            datepickers.init();
        }
    };
}();

$(function () {
    assistance.init();
});