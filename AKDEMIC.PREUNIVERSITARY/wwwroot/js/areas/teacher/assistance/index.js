var PreuniversitaryAssistance = function () {

    var studentsDatatable = null;
    var assistanceForm = null;

    var options = {
        responsive: true,
        processing: true,
        serverSide: false,
        paging: false,
        ajax: {
            url: "/profesor/asistencia/get".proto().parseURL(),
            dataSrc: "",
        },
        columns: [
            { title: "Código", data: "userName" },
            { title: "Nombre", data: "name" },
            { title: "DNI", data: "dni" },
            {
                title: "Estado",
                data: null,
                orderable: false,
                render: function (data, type, row, meta) {
                    var tmp = "";
                    tmp += `<input hidden name='model.UserGroups[${meta.row}].Id' value='${row.id}' />`;
                    tmp += `<select id='input_${row.id}' name='model.UserGroups[${meta.row}].Status'>`;
                    tmp += "<option value='1'>Asistió</option>";
                    tmp += "<option value='2'>Tardanza</option>";
                    tmp += "<option value='3'>Falta</option>";
                    tmp += "</select>";

                    //tmp += `<input hidden name='model.UserGroups[${meta.row}].Id' value='${row.id}' />`;
                    //tmp +=
                    //    "<label class='m-checkbox m-checkbox--single m-checkbox--solid m-checkbox--brand'>";
                    //tmp += `<input id='input_${row.id}' type='checkbox' name='model.UserGroups[${meta.row}].IsAbsent' value='true' ${row.isAbsent
                    //    ? "checked"
                    //    : ""}/>`;
                    //tmp += `<input name='model.UserGroups[${meta.row}].IsAbsent' type='hidden' value='false' />`;
                    //tmp += "<span></span></label>";
                    return tmp;
                }
            }
        ]
    };

    var datatable = {
        init: function () {
            if (studentsDatatable === null) {
                studentsDatatable = $(".students-datatable").DataTable(options);
            }
            else {
                studentsDatatable.ajax.reload();
            }
        }
    };

    var form = {
        add: {
            submit: function (formElement) {
                var data = $(formElement).serialize();
                $(formElement).find(".btn-submit").addLoader();
                $(formElement).find("input, select").prop("disabled", true);
                $.ajax({
                    data: data,
                    type: "POST",
                    url: $(formElement).attr("action")
                })
                    .always(function () {
                        $(formElement).find(".btn-submit").removeLoader();
                        $(formElement).find("input, select").prop("disabled", false);
                    })
                    .done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        $("#add-modal").modal("hide");
                    })
                    .fail(function (e) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (e.responseText != null) $("#form_msg_txt").html(e.responseText);
                        else $("#form_msg_txt").html(_app.constants.ajax.message.error);
                        $("#form_msg").removeClass("m--hide").show();
                    });
            },
            reset: function () {
                assistanceForm.resetForm();
                $("#createAlert").addClass("m--hide").hide();
            }
        }
    };

    var select2 = {
        init: function() {
            this.temary.init();
        },
        temary: {
            init: function () {
                $.ajax({
                    url: "/profesor/asistencia/temarios".proto().parseURL()
                }).done(function (result) {
                    $(".select2-temary").select2({
                        data: result.items
                    });
                    if (result.selected) {
                        $(".select2-temary").val(result.selected).trigger("change");
                    }
                });
            }
        }
    }

    var validate = {
        init: function () {
            assistanceForm = $("#assistance-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.add.submit(formElement);
                }
            });
        }
    };

    var events = {
        init: function () {
        }
    };

    return {
        init: function () {
            events.init();
            validate.init();
            select2.init();
            datatable.init();
        }
    }
}();

$(function () {
    PreuniversitaryAssistance.init();
});