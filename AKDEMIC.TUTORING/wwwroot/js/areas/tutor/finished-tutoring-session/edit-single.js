var TutoringAssistance = function () {

    var studentsDatatable = null;
    var assistanceForm = null;
    var observationsValue = $("#Observation").val();
    var id = $("#Id").val();

    var options = {
        data: {
            source: {
                read: {
                    method: "GET",
                    url: `${location.pathname}/alumnos/get`.proto().parseURL()
                }
            }
        },
        pagination: false,
        columns: [
            {
                field: "tutoringStudent.student.user.userName",
                title: "Código",
                width: 120
            },
            {
                field: "tutoringStudent.student.user.rawFullName",
                title: "Nombre Completo",
                width: 250
            },
            {
                field: "grade",
                title: "Observaciones",
                template: function (row, index) {
                    var tmp = "";
                    tmp += `<div class="form-group m-form__group"><textarea name='model[${index}].Observations' class="form-control">${observationsValue || ""}</textarea></div>`;
                    return tmp;
                }
            },
            {
                field: "absent",
                title: "Inasistencia",
                template: function (row, index) {
                    var tmp = "";
                    tmp += `<input hidden name='model[${index}].TutoringStudentStudentId' value='${row.tutoringStudentStudentId}' />`;
                    tmp += "<label class='m-checkbox m-checkbox--single m-checkbox--solid m-checkbox--brand'>";
                    tmp += `<input id='input_${row.tutoringStudentStudentId}' type='checkbox' name='model[${index}].IsAbsent' value='true' ${row.absent ? "checked" : ""}/>`;
                    tmp += `<input name='model[${index}].IsAbsent' type='hidden' value='false' />`;
                    tmp += "<span></span></label>";
                    return tmp;
                }
            }
        ]
    };

    var datatable = {
        init: function () {
            studentsDatatable = $(".students-datatable").mDatatable(options);
        },
        destroy: function () {
            studentsDatatable.destroy();
            studentsDatatable = null;
        }
    }

    var form = {
        submit: function (formElement) {
            $("#form_msg").addClass("m--hide").hide();
            $("#form_msg_txt").html("");
            var data = new FormData($(formElement).get(0));
            $(formElement).find("input").prop("disabled", true);
            $(formElement).find("[type='submit']").addLoader();
            $.ajax({
                url: $(formElement).attr("action"),
                data: data,
                method: "post",
                contentType: false,
                processData: false
            }).always(function () {
                $(formElement).find("input").prop("disabled", false);
                $(formElement).find("[type='submit']").removeLoader();
            }).done(function () {
                toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                studentsDatatable.reload();
                window.location.href = '/tutor/sesiones-finalizadas';
            }).fail(function (e) {
                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                if (e.responseText != null) $("#form_msg_txt").html(e.responseText);
                else $("#form_msg_txt").html(_app.constants.toastr.message.error.task);
                $("#form_msg").removeClass("m--hide").show();
            });
        }
    }

    var fileInputs = {
        init: function () {
            this.file.init();
        },
        file: {
            init: function () {
                $("#File").on("change",
                    function (e) {
                        var tgt = e.target || window.event.srcElement,
                            files = tgt.files;
                        // FileReader support
                        if (FileReader && files && files.length) {
                            var fr = new FileReader();
                            fr.onload = function () {
                                $("#current-file").attr("src", fr.result);
                            }
                            fr.readAsDataURL(files[0]);
                        }
                        // Not supported
                        else {
                            console.log("File Reader not supported.");
                        }
                    });
            }
        }
    };

    var validate = {
        init: function () {
            assistanceForm = $("#form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.submit(formElement);
                }
            });
        }
    }

    var events = {
        init: function () {
            $("#btn_download_file").on("click", function () {
                $.fileDownload(`/tutor/sesiones-finalizadas/${id}/descargar-archivo`.proto().parseURL())
                    .done(function () {
                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                    }).fail(function () {
                        toastr.error("No se pudo descargar el archivo", "Error");
                    });
            });
        }
    }
    return {
        init: function () {
            events.init();
            datatable.init();
            validate.init();
            fileInputs.init();
        }
    }
}();

$(function () {
    TutoringAssistance.init();
});